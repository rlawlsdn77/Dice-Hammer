using System.Collections.Generic;
using UnityEngine;

// 조합 · 램프 · 잭팟 수치 (기획서 3-5, 5 PairConfig). 판 중에 바뀌는 값(지금 짝 · 램프)은 PairTracker가 가진다.
[CreateAssetMenu(fileName = "PairConfig", menuName = "Scriptable Objects/PairConfig")]
public class PairConfig : ScriptableObject
{
    [Header("잭팟")]
    public float jackpotLockTime = 8f;         // 잭팟 후 '정산 중' 잠금 (초)

    [Header("첫 사이클 (합 7 짝, 칸 순서 = PairRole)")]
    public DicePair[] firstPairs =
    {
        new DicePair(1, 6, PairEffectType.ChainBlast),
        new DicePair(2, 5, PairEffectType.WallSlam),
        new DicePair(3, 4, PairEffectType.ShockBarrier),
    };

    [Header("역할별 효과 후보 (잭팟마다 하나씩 뽑음)")]
    public PairEffectType[] attackEffects = { PairEffectType.ChainBlast, PairEffectType.LightningStorm, PairEffectType.ChipRain };
    public PairEffectType[] controlEffects = { PairEffectType.WallSlam, PairEffectType.MarkAll };
    public PairEffectType[] supportEffects = { PairEffectType.ShockBarrier, PairEffectType.FreeSpin, PairEffectType.DoubleDown };

    public PairEffectType[] GetEffects(PairRole role)
    {
        if (role == PairRole.Control) return controlEffects;
        if (role == PairRole.Support) return supportEffects;
        return attackEffects;
    }

    // 역할의 후보 중 하나를 뽑는다. 가능하면 직전(previous)과 다른 효과
    public PairEffectType PickEffect(PairRole role, PairEffectType previous)
    {
        PairEffectType[] candidates = GetEffects(role);

        // 직전 효과를 뺀 후보 목록
        List<PairEffectType> others = new List<PairEffectType>();
        foreach (PairEffectType effect in candidates)
        {
            if (effect != previous)
                others.Add(effect);
        }

        // 뺄 수 없으면(후보가 직전 효과뿐이면) 전체에서 뽑는다
        if (others.Count == 0)
            return candidates[Random.Range(0, candidates.Length)];

        return others[Random.Range(0, others.Count)];
    }
}
