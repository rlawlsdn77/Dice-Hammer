using System.Collections.Generic;
using UnityEngine;

// 조합 효과 3종 (① 연쇄 폭발 · ② 벽꽝 · ③ 감전 보호막). PlayerSwing이 조합이 터졌을 때 Run을 부른다 (면 효과 다음).
// 조합 효과 피해는 파생 피해라 면 효과는 없고 숫자 피해만 준다 (표식 +20%는 Enemy.TakeDamage가 붙임).
// 표시: 가운데 아래 배너(UI_Banner) + 폭발 · 감전 범위 바닥 원. 벽꽝은 적이 넉백 색(분홍)으로 밀려나는 것으로 보인다.
public class PairEffectRunner : MonoBehaviour
{
    // 범위 원을 보여 주는 시간 (초)
    private const float CircleShowTime = 0.25f;

    [SerializeField] private PairConfig pairConfig;
    [SerializeField] private LayerMask enemyLayers;     // 폭발 · 감전에 맞을 적을 찾는 레이어 (Enemy)
    [SerializeField] private GameObject circlePrefab;   // 범위 바닥 원 (Art/Prefab/EffectCircle). 모자라면 더 만든다
    [SerializeField] private UI_Banner banner;          // "SEVEN BREAK!" · "JACKPOT!" 글자

    [Header("범위 원 색")]
    [SerializeField] private Color chainBlastColor = new Color(1f, 0.75f, 0.2f, 1f);   // ① 금색 (램프 색과 같은 계열)
    [SerializeField] private Color shockColor = new Color(0.55f, 0.9f, 0.25f, 1f);      // ③ 연두

    private PlayerController playerController;   // 발 위치
    private PlayerHealth playerHealth;           // 감전 보호막

    // OverlapSphere 결과 버퍼와 폭발에 맞을 적 (매번 새로 만들지 않게)
    private readonly Collider[] overlapBuffer = new Collider[64];
    private List<Enemy> blastTargets = new List<Enemy>();

    // 범위 원 (만든 것을 계속 다시 씀)
    private List<GameObject> circles = new List<GameObject>();
    private int shownCircleCount;      // 이번에 켠 원 수
    private float circleRemainTime;    // 0보다 크면 원을 보여 주는 중
    private MaterialPropertyBlock circleBlock;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();
        circleBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        // 시간이 되면 범위 원을 끈다
        if (circleRemainTime > 0f)
        {
            circleRemainTime -= Time.deltaTime;
            if (circleRemainTime <= 0f)
                HideCircles();
        }
    }

    // effect 조합 효과를 낸다. hitEnemies = 이번 타격에 맞은 적, swingDirection = 휘두른 방향 (월드, 길이 1).
    // 잭팟이면 배너를 잭팟으로 띄운다
    public void Run(PairEffectType effect, List<Enemy> hitEnemies, Vector3 swingDirection, bool isJackpot)
    {
        HideCircles();

        if (effect == PairEffectType.ChainBlast)
        {
            ChainBlast(hitEnemies);
        }
        else if (effect == PairEffectType.WallSlam)
        {
            // 맞은 적 전부를 휘두른 방향으로 민다 (5 강타의 넉백을 덮어씀). 레일에 부딪히면 Enemy가 피해를 받는다
            foreach (Enemy enemy in hitEnemies)
                enemy.Knockback(swingDirection, pairConfig.wallSlamDistance, pairConfig.wallSlamDamage);
        }
        else if (effect == PairEffectType.ShockBarrier)
        {
            ShockBarrier();
        }

        if (isJackpot)
            banner.ShowJackpot();
        else
            banner.ShowPairBreak(effect);
    }

    // ① 연쇄 폭발: 맞은 적마다 그 자리에서 폭발. 폭발 범위에 몸이 걸친 적을 먼저 다 모은 뒤 한 번씩만 피해
    private void ChainBlast(List<Enemy> hitEnemies)
    {
        blastTargets.Clear();
        foreach (Enemy source in hitEnemies)
        {
            ShowCircle(source.transform.position, pairConfig.chainBlastRadius, chainBlastColor);
            CollectEnemies(source.transform.position, pairConfig.chainBlastRadius, blastTargets);
        }

        foreach (Enemy enemy in blastTargets)
            enemy.TakeDamage(pairConfig.chainBlastDamage);
    }

    // ③ 감전 보호막: 보호막 1겹(있으면 덮어씀) + 플레이어 주변 적에게 한 번 피해
    private void ShockBarrier()
    {
        playerHealth.GiveBarrier(pairConfig.shockBarrierDuration);

        ShowCircle(transform.position, pairConfig.shockRadius, shockColor);
        blastTargets.Clear();
        CollectEnemies(transform.position, pairConfig.shockRadius, blastTargets);
        foreach (Enemy enemy in blastTargets)
            enemy.TakeDamage(pairConfig.shockDamage);
    }

    // center 둘레 radius m 안에 몸이 걸친 살아 있는 적을 targets에 더한다 (이미 있는 적은 빼고)
    private void CollectEnemies(Vector3 center, float radius, List<Enemy> targets)
    {
        int count = Physics.OverlapSphereNonAlloc(center, radius, overlapBuffer, enemyLayers);
        for (int i = 0; i < count; i++)
        {
            if (overlapBuffer[i].TryGetComponent(out Enemy enemy) == false || enemy.IsDead || targets.Contains(enemy))
                continue;
            targets.Add(enemy);
        }
    }

    // position 바닥에 반지름 radius m, color 색 원을 CircleShowTime 동안 보여 준다 (원이 모자라면 하나 더 만든다)
    private void ShowCircle(Vector3 position, float radius, Color color)
    {
        if (circles.Count <= shownCircleCount)
            circles.Add(Instantiate(circlePrefab, transform.parent));

        GameObject circle = circles[shownCircleCount];
        shownCircleCount++;

        // 높이는 발 + 0.03m (부채꼴 위 · 십자 아래, 6 폭발 원과 같음)
        float floorY = playerController.FootPosition.y + 0.03f;
        float size = radius * 2f;
        circle.transform.position = new Vector3(position.x, floorY, position.z);
        circle.transform.localScale = new Vector3(size, size, 1f);

        circleBlock.SetColor("_Color", color);
        circle.GetComponent<Renderer>().SetPropertyBlock(circleBlock);
        circle.SetActive(true);
        circleRemainTime = CircleShowTime;
    }

    private void HideCircles()
    {
        foreach (GameObject circle in circles)
            circle.SetActive(false);
        shownCircleCount = 0;
    }
}
