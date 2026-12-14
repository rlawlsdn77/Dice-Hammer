using UnityEngine;

// 룰렛 굴리개 (기획서 3-7). 플레이어와 keepDistanceMin ~ keepDistanceMax m를 유지하다가,
// 간격마다 바닥에 붉은 선 예고(attackTelegraphTime) → 룰렛 휠을 굴리며 chargeDistance m 돌진 (chargeSpeed m/s, 다른 적은 통과).
// 돌진이 플레이어에 닿으면 attack 피해. 보호막이 막으면 shieldStunTime초 기절, 레일에 부딪혀도 wallStunTime초 기절 (기절 동안 받는 피해 +stunDamageBonus).
public class RouletteRoller : Enemy
{
    [SerializeField] private Transform wheel;      // 앞에 든 룰렛 휠 (자식). 돌진 중에 굴러감
    [SerializeField] private LayerMask chargePassLayers;   // 돌진 중 통과하는 레이어 (Enemy)

    private bool isCharging;
    private Vector3 chargeDirection;
    private float chargeMovedDistance;
    private bool hasHitTarget;   // 이번 돌진에 이미 플레이어를 쳤는지

#if UNITY_EDITOR
    // 편집 중: 예고 선을 몸 앞에서부터 돌진 거리만큼 (폭 = 몸 지름 + 대상 몸 지름 정도)
    protected override void BakeTelegraph(float height)
    {
        float length = enemyConfig.chargeDistance;
        BakeUtility.SetLocalPosition(telegraph.transform, new Vector3(0f, height, length * 0.5f));
        BakeUtility.SetLocalScale(telegraph.transform, new Vector3(enemyConfig.attackRadius * 2f, length, 1f));
    }
#endif

    protected override void OnSpawned()
    {
        isCharging = false;
    }

    protected override void OnAttackCancelled()
    {
        StopCharge();
    }

    protected override void UpdateBehavior()
    {
        attackElapsedTime += Time.deltaTime;

        if (isCharging)
        {
            UpdateCharge();
            return;
        }

        if (isTelegraphing)
        {
            UpdateLineTelegraph();
            return;
        }

        // 거리 유지: 가까우면 물러나고, 멀면 다가가고, 그 사이면 서서 간격마다 예고
        Vector3 toTarget = GetFlatToTarget();
        float distance = toTarget.magnitude;
        TurnTowards(toTarget);

        if (distance < enemyConfig.keepDistanceMin)
            characterController.Move(-toTarget.normalized * enemyConfig.speed * Time.deltaTime);
        else if (distance > enemyConfig.keepDistanceMax)
            characterController.Move(toTarget.normalized * enemyConfig.speed * Time.deltaTime);
        else if (attackElapsedTime >= enemyConfig.attackInterval)
        {
            transform.rotation = Quaternion.LookRotation(toTarget);
            StartTelegraph();
            SetLineFill(0f);
        }
    }

    // 선 예고: 진한 부분이 몸 쪽에서부터 앞으로 자란다. 다 차면 돌진
    private void UpdateLineTelegraph()
    {
        telegraphElapsedTime += Time.deltaTime;
        float ratio = Mathf.Min(1f, telegraphElapsedTime / enemyConfig.attackTelegraphTime);
        SetLineFill(ratio);

        if (telegraphElapsedTime >= enemyConfig.attackTelegraphTime)
        {
            isTelegraphing = false;
            telegraph.SetActive(false);
            StartCharge();
        }
    }

    private void SetLineFill(float ratio)
    {
        telegraphFill.localScale = new Vector3(1f, ratio, 1f);
        telegraphFill.localPosition = new Vector3(0f, -0.5f + ratio * 0.5f, telegraphFill.localPosition.z);
    }

    private void StartCharge()
    {
        isCharging = true;
        hasHitTarget = false;
        chargeDirection = transform.forward;
        chargeMovedDistance = 0f;
        characterController.excludeLayers = chargePassLayers;
    }

    private void StopCharge()
    {
        if (isCharging == false)
            return;
        isCharging = false;
        attackElapsedTime = 0f;
        characterController.excludeLayers = 0;
    }

    // 돌진: 같은 속도로 chargeDistance m. 플레이어에 닿으면 한 번 피해, 레일에 부딪히면 멈추고 기절
    private void UpdateCharge()
    {
        float step = Mathf.Min(enemyConfig.chargeSpeed * Time.deltaTime, enemyConfig.chargeDistance - chargeMovedDistance);
        isWallHit = false;
        characterController.Move(chargeDirection * step);
        chargeMovedDistance += step;
        wheel.Rotate(Vector3.right, step / enemyConfig.wheelRadius * Mathf.Rad2Deg, Space.Self);

        // 1. 플레이어에 닿음 (몸이 겹치거나 맞닿음)
        if (hasHitTarget == false && GetFlatToTarget().magnitude <= Radius + targetRadius + 0.1f)
        {
            hasHitTarget = true;
            HurtResult result = targetHealth.TakeDamage(enemyConfig.attack);
            if (result == HurtResult.Blocked)
            {
                StopCharge();
                Stun(enemyConfig.shieldStunTime, enemyConfig.stunDamageBonus);
                return;
            }
        }

        // 2. 레일에 부딪힘
        if (isWallHit)
        {
            StopCharge();
            Stun(enemyConfig.wallStunTime, enemyConfig.stunDamageBonus);
            return;
        }

        // 3. 다 달림
        if (chargeMovedDistance >= enemyConfig.chargeDistance - 0.001f)
            StopCharge();
    }
}
