using System.Collections.Generic;
using UnityEngine;

// 면 효과 6종. PlayerSwing이 판정이 끝날 때 맞은 적과 함께 Run을 부른다 (적중했을 때만).
// 면 피해도 여기서 준다 (2 연타는 두 번 주므로). 6 폭발의 원 판정은 PlayerSwing이 하고, 여기서는 범위만 잠깐 보여 준다.
// 표시: 3 번개 = 옮겨 간 선, 6 폭발 = 범위 원. 맞은 적 번쩍임 · 표식 원 · 넉백 색은 Enemy, 보호막 원은 PlayerHealth가 보여 준다.
public class FaceEffectRunner : MonoBehaviour
{
    // 6 폭발 범위 원을 보여 주는 시간 (초)
    private const float BlastFlashTime = 0.2f;

    // 3 번개 선을 보여 주는 시간 (초), 선을 꺾는 점 수, 꺾인 점을 옆으로 흔드는 폭 (m)
    private const float LightningShowTime = 0.25f;
    private const int LightningPointCount = 8;
    private const float LightningJitter = 0.3f;

    [SerializeField] private LayerMask enemyLayers;   // 3 번개가 옮겨 갈 적을 찾는 레이어 (Enemy)
    [SerializeField] private GameObject blastFlash;   // 6 폭발 범위를 보여 주는 바닥 원 (Player_Root/BlastFlash, 평소 꺼짐)
    [SerializeField] private LineRenderer lightningLinePrefab;   // 3 번개가 옮겨 간 선 (Art/Prefab/LightningLine). 모자라면 더 만든다

    private PlayerController playerController;
    private PlayerHealth playerHealth;

    // 3 번개에서 OverlapSphere 결과를 담는 버퍼와 옮겨 갈 적 (매번 새로 만들지 않게)
    private readonly Collider[] overlapBuffer = new Collider[64];
    private List<Enemy> chainTargets = new List<Enemy>();
    private List<Enemy> chainSources = new List<Enemy>();   // chainTargets 각각이 어느 맞은 적에서 옮겨 왔는지

    // 3 번개 선 (만든 것을 계속 다시 씀)
    private List<LineRenderer> lightningLines = new List<LineRenderer>();
    private float lightningRemainTime;    // 0보다 크면 번개 선을 보여 주는 중

    // 2 연타 두 번째 타격
    private List<Enemy> comboTargets = new List<Enemy>();
    private float comboDamage;
    private float comboRemainTime;        // 0보다 크면 두 번째 타격까지 남은 시간

    private float blastFlashRemainTime;   // 0보다 크면 폭발 원을 보여 주는 중

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();
        blastFlash.SetActive(false);
    }

    private void Update()
    {
        // 1. 2 연타: 시간이 되면 두 번째 타격
        if (comboRemainTime > 0f)
        {
            comboRemainTime -= Time.deltaTime;
            if (comboRemainTime <= 0f)
            {
                foreach (Enemy enemy in comboTargets)
                    enemy.TakeDamage(comboDamage);
            }
        }

        // 2. 6 폭발: 시간이 되면 범위 원을 끈다
        if (blastFlashRemainTime > 0f)
        {
            blastFlashRemainTime -= Time.deltaTime;
            if (blastFlashRemainTime <= 0f)
                blastFlash.SetActive(false);
        }

        // 3. 3 번개: 시간이 되면 선을 끈다
        if (lightningRemainTime > 0f)
        {
            lightningRemainTime -= Time.deltaTime;
            if (lightningRemainTime <= 0f)
            {
                foreach (LineRenderer line in lightningLines)
                    line.gameObject.SetActive(false);
            }
        }
    }

    // face 면으로 hitEnemies를 쳤을 때 피해와 면 효과. swingDirection = 휘두른 방향 (월드, 길이 1)
    // damageMultiplier = 해머 직접 피해(면 피해 · 2 연타 두 번째 타격)에 곱하는 값 (피버 1.5, 평소 1). 파생 피해(3 번개)에는 안 곱함
    public void Run(FaceData face, List<Enemy> hitEnemies, Vector3 swingDirection, float damageMultiplier)
    {
        float damage = face.damage * damageMultiplier;

        // 1. 맞은 적마다 면 피해 (죽은 적은 풀로 돌아감)
        foreach (Enemy enemy in hitEnemies)
            enemy.TakeDamage(damage);

        // 2. 면 효과
        switch (face.faceType)
        {
            case FaceType.Mark:
                foreach (Enemy enemy in hitEnemies)
                    enemy.Mark(face.markDuration, face.markDamageBonus);
                break;

            case FaceType.Combo:
                // 첫 타격에 살아남은 적만 두 번째 타격 대상으로 둔다
                comboTargets.Clear();
                foreach (Enemy enemy in hitEnemies)
                {
                    if (enemy.IsDead == false)
                        comboTargets.Add(enemy);
                }
                comboDamage = damage;
                comboRemainTime = face.comboInterval;
                break;

            case FaceType.Lightning:
                ChainLightning(face, hitEnemies);
                break;

            case FaceType.Shield:
                playerHealth.GiveBarrier(face.barrierDuration);
                break;

            case FaceType.Smash:
                // 플레이어에서 적 쪽으로 민다. 적이 플레이어와 같은 자리에 있으면 휘두른 방향으로
                foreach (Enemy enemy in hitEnemies)
                {
                    Vector3 pushDirection = enemy.transform.position - transform.position;
                    pushDirection.y = 0f;
                    if (pushDirection.magnitude < 0.01f)
                        pushDirection = swingDirection;

                    enemy.Knockback(pushDirection, face.knockbackDistance, 0f);   // 넉백만으로는 벽 충돌 피해 없음
                }
                break;

            case FaceType.Blast:
                // 판정한 원(정면 blastOffset m, 반지름 blastRadius m)을 바닥에 잠깐 보여 준다. 높이는 발 + 0.03m (부채꼴 위 · 십자 아래)
                Vector3 center = playerController.FootPosition + swingDirection * face.blastOffset;
                center.y = center.y + 0.03f;
                float size = face.blastRadius * 2f;
                blastFlash.transform.position = center;
                blastFlash.transform.localScale = new Vector3(size, size, 1f);
                blastFlash.SetActive(true);
                blastFlashRemainTime = BlastFlashTime;
                break;
        }
    }

    // 3 번개: 맞은 적에서 chainRange m 안, 이번에 안 맞은 적 중 가까운 적 chainCount명에게 chainDamage씩.
    // 파생 피해라 면 효과(표식 등)는 없고 숫자 피해만 준다
    private void ChainLightning(FaceData face, List<Enemy> hitEnemies)
    {
        chainTargets.Clear();
        chainSources.Clear();

        // 한 명씩 고른다: 아직 안 고른 적 중 맞은 적 누구에게든 가장 가까운 적
        for (int n = 0; n < face.chainCount; n++)
        {
            Enemy closestEnemy = null;
            Enemy closestSource = null;
            float closestDistance = 0f;

            foreach (Enemy source in hitEnemies)
            {
                // 맞은 적 둘레 chainRange 안에 몸이 걸친 적 (죽은 적은 꺼져 있어서 안 잡힘)
                int count = Physics.OverlapSphereNonAlloc(source.transform.position, face.chainRange, overlapBuffer, enemyLayers);
                for (int i = 0; i < count; i++)
                {
                    if (overlapBuffer[i].TryGetComponent(out Enemy candidate) == false)
                        continue;
                    if (candidate.IsDead || hitEnemies.Contains(candidate) || chainTargets.Contains(candidate))
                        continue;

                    Vector3 toCandidate = candidate.transform.position - source.transform.position;
                    toCandidate.y = 0f;
                    float distance = toCandidate.magnitude;

                    if (closestEnemy == null || distance < closestDistance)
                    {
                        closestEnemy = candidate;
                        closestSource = source;
                        closestDistance = distance;
                    }
                }
            }

            if (closestEnemy == null)
                break;   // 옮겨 갈 적이 더 없음

            chainTargets.Add(closestEnemy);
            chainSources.Add(closestSource);
        }

        // 맞은 적에서 옮겨 간 적까지 번개 선을 잠깐 그린다 (선이 모자라면 하나 더 만든다)
        for (int i = 0; i < chainTargets.Count; i++)
        {
            if (lightningLines.Count <= i)
                lightningLines.Add(Instantiate(lightningLinePrefab, transform));

            DrawLightning(lightningLines[i], chainSources[i].transform.position, chainTargets[i].transform.position);
        }
        if (chainTargets.Count > 0)
            lightningRemainTime = LightningShowTime;

        foreach (Enemy enemy in chainTargets)
            enemy.TakeDamage(face.chainDamage);
    }

    // from에서 to까지 지그재그 번개 선. 양 끝은 그대로 두고 가운데 점들만 옆으로 무작위로 흔든다
    private void DrawLightning(LineRenderer line, Vector3 from, Vector3 to)
    {
        Vector3 side = Vector3.Cross(to - from, Vector3.up).normalized;   // 선과 수직인 바닥 방향

        line.positionCount = LightningPointCount;
        for (int i = 0; i < LightningPointCount; i++)
        {
            float t = i / (float)(LightningPointCount - 1);   // 0 = from, 1 = to
            Vector3 point = Vector3.Lerp(from, to, t);
            if (i > 0 && i < LightningPointCount - 1)
                point = point + side * Random.Range(-LightningJitter, LightningJitter);

            line.SetPosition(i, point);
        }
        line.gameObject.SetActive(true);
    }
}
