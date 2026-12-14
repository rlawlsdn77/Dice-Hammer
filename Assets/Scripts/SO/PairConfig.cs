using UnityEngine;

// 조합 · 잭팟 수치.
// 판 중에 바뀌는 값(지금 짝 · 켜진 램프 · 기록)은 PairTracker가 가진다.
[CreateAssetMenu(fileName = "PairConfig", menuName = "Scriptable Objects/PairConfig")]
public class PairConfig : ScriptableObject
{
    [Header("잭팟")]
    public float jackpotLockTime = 8f;         // 잭팟 뒤 조합이 안 터지는 시간 (초)

    [Header("① 연쇄 폭발: 이번 타격에 맞은 적마다 그 자리에서 폭발 (한 적은 한 번만 맞음)")]
    public float chainBlastDamage = 30f;
    public float chainBlastRadius = 2f;        // m

    [Header("② 벽꽝: 맞은 적 전부를 휘두른 방향으로 밀고, 레일에 부딪히면 피해")]
    public float wallSlamDistance = 6f;        // m (5 강타의 넉백 대신)
    public float wallSlamDamage = 30f;         // 레일에 부딪혔을 때

    [Header("③ 감전 보호막: 보호막 1겹 + 플레이어 주변 적에게 한 번 피해")]
    public float shockBarrierDuration = 6f;    // 초 (4 방패와 같은 보호막, 있으면 덮어씀)
    public float shockRadius = 3f;             // m
    public float shockDamage = 20f;

    [Header("램프 칸 효과 (순서 = 램프 칸 순서)")]
    // 짝 숫자는 판 시작 · 잭팟 때 무작위로 뽑고, 효과는 칸에 고정
    public PairEffectType[] slotEffects =
    {
        PairEffectType.ChainBlast,
        PairEffectType.WallSlam,
        PairEffectType.ShockBarrier,
    };
}
