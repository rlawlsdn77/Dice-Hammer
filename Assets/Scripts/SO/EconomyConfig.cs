using UnityEngine;

// 칩 · 각인소 수치 (기획서 4-6). 처치 칩은 EnemyConfig.chipReward, 클리어 칩은 WaveData.clearChips.
[CreateAssetMenu(fileName = "EconomyConfig", menuName = "Scriptable Objects/EconomyConfig")]
public class EconomyConfig : ScriptableObject
{
    [Header("각인")]
    public int engravePrice = 40;          // 1단계 가격 (칩)
    public int shopSlotCount = 4;          // 각인소에 진열하는 각인 수 (안 산 것 중 무작위)
    public EngravingData[] engravings;     // 각인 9종

    [Header("회복약 (각인소에 늘 진열, 방문당 1번)")]
    public int potionPrice = 20;
    public float potionHeal = 25f;
}
