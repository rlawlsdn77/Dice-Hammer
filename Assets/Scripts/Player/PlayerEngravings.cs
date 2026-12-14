using System;
using System.Collections.Generic;
using UnityEngine;

// 이번 판에 산 각인 (판이 끝나면 사라짐). 면 · 조합 효과는 각인을 받는 수치를 Get(stat)으로 읽는다
// (원래 수치 + 산 각인을 산 순서대로 적용). 원래 수치 에셋(FaceData · PairEffectData)은 바꾸지 않는다.
public class PlayerEngravings : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;   // 각인 9종 (편집 중 최대값 계산)
    [SerializeField] private FaceData[] faceDatas;          // 면 6개 (원래 수치)
    [SerializeField] private PairConfig pairConfig;         // 조합 효과 3개 (원래 수치)

    private readonly List<EngravingData> owned = new List<EngravingData>();

    // 산 각인 (산 순서)
    public IReadOnlyList<EngravingData> Owned => owned;

    // 각인을 살 때마다 (면 효과 표 등이 다시 그림)
    public event Action OnChanged;

    public bool Has(EngravingData engraving) => owned.Contains(engraving);

    public void Add(EngravingData engraving)
    {
        if (Has(engraving))
            return;
        owned.Add(engraving);
        OnChanged?.Invoke();
    }

    // stat의 지금 값 (원래 수치 + 산 각인)
    public float Get(EngravingStat stat)
    {
        float value = GetBase(stat);
        foreach (EngravingData engraving in owned)
            value = engraving.Modify(stat, value);
        return value;
    }

    public int GetInt(EngravingStat stat) => Mathf.RoundToInt(Get(stat));

    // engraving을 사면 그 첫 수치가 어떻게 바뀌는지 (각인소 설명 {0} → {1}). 이미 산 각인이면 산 때의 바뀜
    public void Preview(EngravingData engraving, out float before, out float after)
    {
        EngravingStat stat = engraving.modifiers[0].stat;
        before = GetBase(stat);
        foreach (EngravingData other in owned)
        {
            if (other != engraving)
                before = other.Modify(stat, before);
        }
        after = engraving.Modify(stat, before);
    }

#if UNITY_EDITOR
    // 편집 중: 각인을 다 샀을 때 stat 값 (미리 만들어 둘 수를 정할 때)
    public float GetMaxForBake(EngravingStat stat)
    {
        float value = GetBase(stat);
        foreach (EngravingData engraving in economyConfig.engravings)
            value = Mathf.Max(value, engraving.Modify(stat, value));
        return value;
    }
#endif

    // 각인 없는 원래 수치
    private float GetBase(EngravingStat stat)
    {
        switch (stat)
        {
            case EngravingStat.MarkDuration: return GetFace(FaceType.Mark).markDuration;
            case EngravingStat.ComboHitCount: return GetFace(FaceType.Combo).comboHitCount;
            case EngravingStat.ChainCount: return GetFace(FaceType.Lightning).chainCount;
            case EngravingStat.BarrierDuration: return GetFace(FaceType.Shield).barrierDuration;
            case EngravingStat.KnockbackDistance: return GetFace(FaceType.Smash).knockbackDistance;
            case EngravingStat.BlastRadius: return GetFace(FaceType.Blast).blastRadius;
            case EngravingStat.ChainBlastDamage: return pairConfig.GetEffect(PairEffectType.ChainBlast).chainBlastDamage;
            case EngravingStat.ShockDamage: return pairConfig.GetEffect(PairEffectType.ShockBarrier).shockDamage;
        }
        return 0f;   // WallSlamEnemyCollision: 기본은 꺼짐
    }

    private FaceData GetFace(FaceType faceType)
    {
        foreach (FaceData face in faceDatas)
        {
            if (face.faceType == faceType)
                return face;
        }
        return null;
    }
}
