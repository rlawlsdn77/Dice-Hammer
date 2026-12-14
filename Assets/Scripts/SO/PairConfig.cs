using UnityEngine;

// 조합 · 잭팟 수치와 램프 칸 효과.
// 판 중에 바뀌는 값(지금 짝 · 켜진 램프 · 기록)은 PairTracker가 가진다. 효과 이름 · 색 · 수치는 PairEffectData.
[CreateAssetMenu(fileName = "PairConfig", menuName = "Scriptable Objects/PairConfig")]
public class PairConfig : ScriptableObject
{
    [Header("잭팟")]
    public float jackpotLockTime = 8f;         // 잭팟 뒤 조합이 안 터지는 시간 (초)

    [Header("램프 칸 효과 (순서 = 램프 칸 순서)")]
    // 짝 숫자는 판 시작 · 잭팟 때 무작위로 뽑고, 효과는 칸에 고정
    public PairEffectData[] lampEffects;

    // effect 종류의 효과 데이터 (램프 칸에서 찾음)
    public PairEffectData GetEffect(PairEffectType effect)
    {
        foreach (PairEffectData data in lampEffects)
        {
            if (data.effectType == effect)
                return data;
        }
        return null;
    }
}
