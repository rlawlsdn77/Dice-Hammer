using System.Collections.Generic;
using UnityEngine;

// 조합 효과 3종 (① 연쇄 폭발 · ② 벽꽝 · ③ 감전 보호막). PlayerSwing이 조합이 터졌을 때 Run을 부른다 (면 효과 다음).
// 조합 효과 피해는 파생 피해라 면 효과는 없고 숫자 피해만 준다 (표식 +20%는 Enemy.TakeDamage가 붙임).
// 표시: 가운데 아래 배너(UI_Banner) + 폭발 · 감전 범위 바닥 원. 벽꽝은 적이 넉백 색(분홍)으로 밀려나는 것으로 보인다.
// 효과 수치 · 색은 PairEffectData, 표시 시간은 FeedbackConfig. 범위 원은 편집 중에 미리 만들어 둔다 (Bake).
public class PairEffectRunner : MonoBehaviour, IBakeable
{
    [SerializeField] private PairConfig pairConfig;
    [SerializeField] private FeedbackConfig feedbackConfig;
    [SerializeField] private LayerMask enemyLayers;     // 폭발 · 감전에 맞을 적을 찾는 레이어 (Enemy)
    [SerializeField] private PrebakedPool circles;      // 미리 만든 범위 바닥 원 (Player_Root/EffectCircles, Art/Prefab/EffectCircle)
    [SerializeField] private UI_Banner banner;          // "SEVEN BREAK!" · "JACKPOT!" 글자
    [SerializeField] private PlayerEngravings engravings;   // 각인 도화선 (연쇄 폭발 피해) · 당구 (벽꽝 적끼리 충돌) · 고압선 (감전 피해)

    private PlayerController playerController;   // 발 위치
    private PlayerHealth playerHealth;           // 감전 보호막

    // OverlapSphere 결과 버퍼와 폭발에 맞을 적 (매번 새로 만들지 않게)
    private readonly Collider[] overlapBuffer = new Collider[64];
    private List<Enemy> blastTargets = new List<Enemy>();

    private float circleRemainTime;    // 0보다 크면 원을 보여 주는 중
    private MaterialPropertyBlock circleBlock;

    // 편집 중: 범위 원을 effectCircleCount개 만들어 둔다
    public void Bake()
    {
#if UNITY_EDITOR
        circles.Bake(feedbackConfig.effectCircleCount);
#endif
    }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();
        circleBlock = new MaterialPropertyBlock();
    }

    // 시간이 되면 범위 원을 끈다
    private void Update()
    {
        if (circleRemainTime <= 0f)
            return;

        circleRemainTime -= Time.deltaTime;
        if (circleRemainTime <= 0f)
            circles.HideAll();
    }

    // effect 조합 효과를 낸다. hitEnemies = 이번 타격에 맞은 적, swingDirection = 휘두른 방향 (월드, 길이 1).
    // 잭팟이면 배너를 잭팟으로 띄운다
    public void Run(PairEffectType effect, List<Enemy> hitEnemies, Vector3 swingDirection, bool isJackpot)
    {
        circles.HideAll();
        PairEffectData data = pairConfig.GetEffect(effect);

        if (effect == PairEffectType.ChainBlast)
        {
            ChainBlast(data, hitEnemies);
        }
        else if (effect == PairEffectType.WallSlam)
        {
            // 맞은 적 전부를 휘두른 방향으로 민다 (5 강타의 넉백을 덮어씀). 레일에 부딪히면 Enemy가 피해를 받는다.
            // 각인 당구가 있으면 다른 적과 부딪혀도 두 적 모두 충돌 피해 × billiardDamageRatio
            float enemyHitDamage = 0f;
            if (engravings.Get(EngravingStat.WallSlamEnemyCollision) > 0f)
                enemyHitDamage = data.wallSlamDamage * data.billiardDamageRatio;

            foreach (Enemy enemy in hitEnemies)
                enemy.Knockback(swingDirection, data.wallSlamDistance, data.wallSlamDamage, enemyHitDamage);
        }
        else if (effect == PairEffectType.ShockBarrier)
        {
            ShockBarrier(data);
        }

        if (isJackpot)
            banner.ShowJackpot();
        else
            banner.ShowPairBreak(data);
    }

    // ① 연쇄 폭발: 맞은 적마다 그 자리에서 폭발. 폭발 범위에 몸이 걸친 적을 먼저 다 모은 뒤 한 번씩만 피해
    private void ChainBlast(PairEffectData data, List<Enemy> hitEnemies)
    {
        blastTargets.Clear();
        foreach (Enemy source in hitEnemies)
        {
            ShowCircle(source.transform.position, data.chainBlastRadius, data.color);
            CollectEnemies(source.transform.position, data.chainBlastRadius, blastTargets);
        }

        foreach (Enemy enemy in blastTargets)
            enemy.TakeDamage(HitInfo.Derived(engravings.Get(EngravingStat.ChainBlastDamage)));
    }

    // ③ 감전 보호막: 보호막 1겹(있으면 덮어씀) + 플레이어 주변 적에게 한 번 피해
    private void ShockBarrier(PairEffectData data)
    {
        playerHealth.GiveBarrier(data.shockBarrierDuration);

        ShowCircle(transform.position, data.shockRadius, data.color);
        blastTargets.Clear();
        CollectEnemies(transform.position, data.shockRadius, blastTargets);
        foreach (Enemy enemy in blastTargets)
            enemy.TakeDamage(HitInfo.Derived(engravings.Get(EngravingStat.ShockDamage)));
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

    // position 바닥에 반지름 radius m, color 색 원을 잠깐 보여 준다 (미리 만든 원이 모자라면 안 보여 줌)
    private void ShowCircle(Vector3 position, float radius, Color color)
    {
        GameObject circle = circles.Get();
        if (circle == null)
            return;

        float floorY = playerController.FootPosition.y + feedbackConfig.effectCircleHeight;
        float size = radius * 2f;
        circle.transform.position = new Vector3(position.x, floorY, position.z);
        circle.transform.localScale = new Vector3(size, size, 1f);

        circleBlock.SetColor("_Color", color);
        circle.GetComponent<Renderer>().SetPropertyBlock(circleBlock);
        circle.SetActive(true);
        circleRemainTime = feedbackConfig.effectCircleTime;
    }
}
