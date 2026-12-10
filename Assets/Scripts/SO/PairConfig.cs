using UnityEngine;

// 조합 · 잭팟 수치.
// 판 중에 바뀌는 값(지금 짝 · 켜진 램프 · 기록)은 PairTracker가 가진다.
[CreateAssetMenu(fileName = "PairConfig", menuName = "Scriptable Objects/PairConfig")]
public class PairConfig : ScriptableObject
{
    [Header("잭팟")]
    public float jackpotLockTime = 8f;         // 잭팟 뒤 조합이 안 터지는 시간 (초)

    [Header("램프 칸 효과 (순서 = 램프 칸 순서)")]
    // 짝 숫자는 판 시작 · 잭팟 때 무작위로 뽑고, 효과는 칸에 고정
    public PairEffectType[] slotEffects =
    {
        PairEffectType.ChainBlast,
        PairEffectType.WallSlam,
        PairEffectType.ShockBarrier,
    };
}
