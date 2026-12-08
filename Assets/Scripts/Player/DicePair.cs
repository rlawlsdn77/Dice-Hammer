// 조합 (기획서 3-5): 램프 한 칸에 걸리는 '짝 1개 + 효과 1개'

// 램프 칸 = 역할 (0 광역 공격 · 1 제어 · 2 방어·버프)
public enum PairRole { Attack, Control, Support }

// 조합 효과 8종 (기획서 3-5, 4-2)
public enum PairEffectType { ChainBlast, LightningStorm, ChipRain, WallSlam, MarkAll, ShockBarrier, FreeSpin, DoubleDown }

[System.Serializable]
public struct DicePair
{
    public int pipA;
    public int pipB;
    public PairEffectType effect;

    public DicePair(int pipA, int pipB, PairEffectType effect) { this.pipA = pipA; this.pipB = pipB; this.effect = effect; }

    // 순서 상관없이 a · b가 이 짝인지
    public bool IsPairOf(int a, int b) => (pipA == a && pipB == b) || (pipA == b && pipB == a);

    // 합 7이면 배너 "SEVEN BREAK!", 아니면 "COMBO!"
    public bool IsSevenSum => pipA + pipB == 7;
}
