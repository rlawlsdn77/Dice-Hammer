using UnityEngine;

// 카드 방패병 (기획서 3-7). 트럼프 카드 방패를 들고 플레이어 쪽으로 천천히 몸을 돌린다 (turnSpeed).
// 정면 가드: 플레이어가 정면 guardAngle 안에 있으면 받는 피해 −guardDamageReduction(파생 피해 포함) · 넉백 무효.
// 5 강타 직접 타격(guardBreakPip)이면 가드가 guardBreakTime초 깨지고(방패를 끔), 그 타격의 피해 · 넉백은 온전히 들어간다.
// 공격 = 방패 밀치기 (원 예고 → 피해 + 플레이어를 pushDistance m 밀어냄). 등 뒤를 잡으면(대시) 가드가 없다.
public class CardShielder : Enemy
{
    [SerializeField] private GameObject shield;   // 카드 방패 (자식). 가드가 깨진 동안 끔

    private float guardBreakRemainTime;           // 0보다 크면 가드가 깨져 있음

    // 가드가 안 깨졌고 플레이어가 정면 guardAngle 안에 있으면 가드 중
    public bool IsGuarding
    {
        get
        {
            if (guardBreakRemainTime > 0f)
                return false;
            float angle = Vector3.Angle(transform.forward, GetFlatToTarget());
            return angle <= enemyConfig.guardAngle * 0.5f;
        }
    }

    protected override bool CanBeKnockedBack => IsGuarding == false;

    protected override void OnSpawned()
    {
        guardBreakRemainTime = 0f;
        shield.SetActive(true);
    }

    // 5 강타 직접 타격이면 가드를 먼저 깨고 피해는 온전히, 가드 중이면 피해를 줄인다
    protected override float AdjustDamage(HitInfo hit)
    {
        if (hit.facePip == enemyConfig.guardBreakPip)
        {
            guardBreakRemainTime = enemyConfig.guardBreakTime;
            shield.SetActive(false);
            return hit.damage;
        }

        if (IsGuarding)
            return hit.damage * (1f - enemyConfig.guardDamageReduction);
        return hit.damage;
    }

    // 쫓아가며 천천히 몸을 돌리고, 공격 거리 안이면 간격마다 밀치기 예고 (예고 중에는 돌지 않음)
    protected override void UpdateBehavior()
    {
        attackElapsedTime += Time.deltaTime;

        if (isTelegraphing)
        {
            UpdateTelegraph();
            return;
        }

        Vector3 toTarget = GetFlatToTarget();
        TurnTowards(toTarget);

        if (toTarget.magnitude <= enemyConfig.attackRange)
        {
            if (attackElapsedTime >= enemyConfig.attackInterval)
                StartTelegraph();
            return;
        }

        characterController.Move(toTarget.normalized * enemyConfig.speed * Time.deltaTime);
    }

    // 밀치기가 닿으면(보호막이 막아도) 플레이어를 방패병 반대쪽으로 민다
    protected override void OnStrikeHit(HurtResult result)
    {
        if (result == HurtResult.Ignored)
            return;
        targetController.Push(GetFlatToTarget(), enemyConfig.pushDistance);
    }

    // 깨진 가드 시간은 넉백 · 기절 중에도 흐른다
    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (guardBreakRemainTime <= 0f || IsDead)
            return;

        guardBreakRemainTime -= Time.deltaTime;
        if (guardBreakRemainTime <= 0f)
            shield.SetActive(true);
    }
}
