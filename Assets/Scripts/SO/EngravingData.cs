using UnityEngine;

// 각인이 바꾸는 수치. 하나가 면 · 조합 효과 수치 한 칸에 대응한다 (PlayerEngravings.GetBase)
public enum EngravingStat
{
    MarkDuration,             // 1 표식 지속 시간
    ComboHitCount,            // 2 연타 타격 수
    ChainCount,               // 3 번개 옮겨 가는 수
    BarrierDuration,          // 4 방패 보호막 시간
    KnockbackDistance,        // 5 강타 넉백 거리
    BlastRadius,              // 6 폭발 반지름
    ChainBlastDamage,         // ① 연쇄 폭발 피해
    WallSlamEnemyCollision,   // ② 벽꽝: 1이면 밀린 적이 다른 적과 부딪혀도 충돌
    ShockDamage,              // ③ 감전 피해
}

// 수치를 어떻게 바꾸는지
public enum EngravingOp { Set, Multiply }

// 각인 하나 (기획서 4-7, 지금은 1단계만). 각인마다 에셋 1개 (Data/Engraving).
// 수치는 modifiers (statType · 연산 · 값)로만 바꾸고, 원래 수치 에셋(FaceData · PairEffectData)은 건드리지 않는다.
[CreateAssetMenu(fileName = "EngravingData", menuName = "Scriptable Objects/EngravingData")]
public class EngravingData : ScriptableObject
{
    [System.Serializable]
    public struct Modifier
    {
        public EngravingStat stat;
        public EngravingOp op;
        public float value;
    }

    public string displayName;     // 각인 이름 (낙인 등)
    public string targetName;      // 대상 (1 표식 · ① 연쇄 폭발 등). 각인소 칸 색 상자에 보임
    public Color color = Color.white;   // 칸 색 (면 색 · 조합 효과 색과 같게)
    [Tooltip("각인소 설명. {0} 지금 값 · {1} 산 뒤 값 (첫 modifier 기준)")]
    public string description;
    public Modifier[] modifiers;

    // value(stat의 지금 값)에 이 각인을 적용한 값
    public float Modify(EngravingStat stat, float value)
    {
        foreach (Modifier modifier in modifiers)
        {
            if (modifier.stat != stat)
                continue;

            if (modifier.op == EngravingOp.Set)
                value = modifier.value;
            else
                value = value * modifier.value;
        }
        return value;
    }
}
