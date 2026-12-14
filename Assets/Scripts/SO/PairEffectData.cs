using UnityEngine;

// 조합 효과 하나의 이름 · 색 · 수치. 효과마다 에셋 1개 (PairEffectData_1_ChainBlast 등 3개).
// 효과 수치는 세 효과가 같은 칸을 갖고, 자기 효과에 쓰는 칸만 채운다 (나머지는 0).
[CreateAssetMenu(fileName = "PairEffectData", menuName = "Scriptable Objects/PairEffectData")]
public class PairEffectData : ScriptableObject
{
    public PairEffectType effectType;
    public string displayName;        // 램프 · 배너에 보이는 이름
    public Color color = Color.white; // 램프 원 · 배너 글자 · 범위 원 색

    [Header("① 연쇄 폭발: 이번 타격에 맞은 적마다 그 자리에서 폭발 (한 적은 한 번만 맞음)")]
    public float chainBlastDamage;
    public float chainBlastRadius;        // m

    [Header("② 벽꽝: 맞은 적 전부를 휘두른 방향으로 밀고, 레일에 부딪히면 피해")]
    public float wallSlamDistance;        // m (5 강타의 넉백 대신)
    public float wallSlamDamage;          // 레일에 부딪혔을 때
    public float billiardDamageRatio = 0.5f;   // 각인 당구: 밀린 적이 다른 적과 부딪히면 두 적 모두 wallSlamDamage × 이 비율

    [Header("③ 감전 보호막: 보호막 1겹 + 플레이어 주변 적에게 한 번 피해")]
    public float shockBarrierDuration;    // 초 (4 방패와 같은 보호막, 있으면 덮어씀)
    public float shockRadius;             // m
    public float shockDamage;
}
