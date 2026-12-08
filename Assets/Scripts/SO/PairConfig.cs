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
        new(1, 6, PairEffectType.ChainBlast),
        new(2, 5, PairEffectType.WallSlam),
        new(3, 4, PairEffectType.ShockBarrier),
    };

    [Header("역할별 효과 후보 (잭팟마다 하나씩 뽑음)")]
    public PairEffectType[] attackEffects = { PairEffectType.ChainBlast, PairEffectType.LightningStorm, PairEffectType.ChipRain };
    public PairEffectType[] controlEffects = { PairEffectType.WallSlam, PairEffectType.MarkAll };
    public PairEffectType[] supportEffects = { PairEffectType.ShockBarrier, PairEffectType.FreeSpin, PairEffectType.DoubleDown };

    public PairEffectType[] GetEffects(PairRole role)
    {
        switch (role)
        {
            case PairRole.Attack:  return attackEffects;
            case PairRole.Control: return controlEffects;
            case PairRole.Support: return supportEffects;
            default: throw new System.ArgumentOutOfRangeException(nameof(role), role, null);
        }
    }

    // 역할의 후보 중 하나를 뽑는다. 가능하면 직전(previous)과 다른 효과
    public PairEffectType PickEffect(PairRole role, PairEffectType previous, System.Random random)
    {
        PairEffectType[] candidates = GetEffects(role);

        int otherCount = 0;
        foreach (PairEffectType effect in candidates)
        {
            if (effect != previous) otherCount++;
        }
        if (otherCount == 0) return candidates[random.Next(candidates.Length)];

        int pick = random.Next(otherCount);
        foreach (PairEffectType effect in candidates)
        {
            if (effect == previous) continue;
            if (pick == 0) return effect;
            pick--;
        }
        return previous;   // 여기에 오지 않음
    }
}
