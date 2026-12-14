using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 면별 효과 표 (화면 오른쪽 위). 판 내내 떠 있어서 숫자마다 무슨 효과인지 언제든 다시 볼 수 있다.
// 줄마다 면 색 칸(발밑 십자와 같은 색 · 숫자 · 아이콘) + 효과 이름 + 짧은 설명. 이름 · 색 · 아이콘 · 설명은 FaceData.
// 각인 없는 표는 편집 중에 미리 채워 두고 (Bake), 각인을 사면 그때만 설명을 다시 쓴다 (각인으로 바뀐 수치는 금색).
public class UI_FaceGuide : MonoBehaviour, IBakeable
{
    // 표 한 줄 = 면 하나
    [System.Serializable]
    public class FaceRow
    {
        public Image colorBox;      // 면 색 칸 (안에 숫자 · 아이콘)
        public Image icon;          // 칸 안 숫자 오른쪽의 흰 아이콘
        public TMP_Text infoText;   // 효과 이름 + 설명
    }

    [SerializeField] private TextData textData;
    [SerializeField] private FaceData[] faceDatas;        // 면 6개의 수치 (1 ~ 6 순서)
    [SerializeField] private PlayerEngravings engravings; // 각인으로 바뀐 수치
    [SerializeField] private FaceRow[] rows;              // 표 6줄 (1 ~ 6 순서)

    // 편집 중: 줄마다 면 색 · 아이콘 · 이름 + 설명을 넣어 둔다 (각인 없음)
    public void Bake()
    {
#if UNITY_EDITOR
        for (int i = 0; i < rows.Length; i++)
        {
            FaceData face = faceDatas[i];
            BakeUtility.SetColor(rows[i].colorBox, face.faceColor);
            BakeUtility.SetSprite(rows[i].icon, face.faceIcon);
            BakeUtility.SetText(rows[i].infoText, GetRowText(face));
        }
#endif
    }

    private void OnEnable()
    {
        engravings.OnChanged += Refresh;
    }

    private void OnDisable()
    {
        engravings.OnChanged -= Refresh;
    }

    // 각인을 샀을 때: 설명을 다시 쓴다
    private void Refresh()
    {
        for (int i = 0; i < rows.Length; i++)
            rows[i].infoText.SetText(GetRowText(faceDatas[i]));
    }

    private string GetRowText(FaceData face)
    {
        string description = string.Format(face.description, GetDescriptionValues(face));
        return string.Format(textData.faceGuideRowFormat, face.displayName, description);
    }

    // 설명의 {0} · {1}에 넣을 효과 수치 (FaceData.description 설명 참고). 각인으로 바뀐 수치는 금색
    private object[] GetDescriptionValues(FaceData face)
    {
        switch (face.faceType)
        {
            case FaceType.Mark:
                return new object[] { Mathf.RoundToInt(face.markDamageBonus * 100f), Value(EngravingStat.MarkDuration, face.markDuration) };
            case FaceType.Combo:
                return new object[] { Value(EngravingStat.ComboHitCount, face.comboHitCount) };
            case FaceType.Lightning:
                return new object[] { Value(EngravingStat.ChainCount, face.chainCount) };
            case FaceType.Shield:
                return new object[] { Value(EngravingStat.BarrierDuration, face.barrierDuration) };
            case FaceType.Smash:
                return new object[] { Value(EngravingStat.KnockbackDistance, face.knockbackDistance) };
            case FaceType.Blast:
                return new object[] { Value(EngravingStat.BlastRadius, face.blastRadius) };
        }
        return new object[0];
    }

    // 각인 반영 값. 원래 값과 다르면 금색 글자
    private string Value(EngravingStat stat, float baseValue)
    {
        float value = engravings.Get(stat);
        if (Mathf.Approximately(value, baseValue))
            return value.ToString("0.##");
        return string.Format(textData.engravedValueFormat, value.ToString("0.##"));
    }
}
