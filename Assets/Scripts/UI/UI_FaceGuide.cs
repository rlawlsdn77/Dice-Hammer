using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 면별 효과 표 (화면 오른쪽 위). 판 내내 떠 있어서 숫자마다 무슨 효과인지 언제든 다시 볼 수 있다.
// 줄마다 면 색 칸(발밑 십자와 같은 색 · 숫자 · 아이콘) + 효과 이름 + 짧은 설명. 이름 · 색 · 아이콘 · 설명은 FaceData.
// 플레이 중에 바뀌지 않으므로 편집 중에 미리 채워 둔다 (Bake).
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
    [SerializeField] private FaceRow[] rows;              // 표 6줄 (1 ~ 6 순서)

    // 편집 중: 줄마다 면 색 · 아이콘 · 이름 + 설명을 넣어 둔다
    public void Bake()
    {
#if UNITY_EDITOR
        for (int i = 0; i < rows.Length; i++)
        {
            FaceData face = faceDatas[i];
            BakeUtility.SetColor(rows[i].colorBox, face.faceColor);
            BakeUtility.SetSprite(rows[i].icon, face.faceIcon);

            string description = string.Format(face.description, GetDescriptionValues(face));
            BakeUtility.SetText(rows[i].infoText, string.Format(textData.faceGuideRowFormat, face.displayName, description));
        }
#endif
    }

    // 설명의 {0} · {1}에 넣을 효과 수치 (FaceData.description 설명 참고)
    private static object[] GetDescriptionValues(FaceData face)
    {
        switch (face.faceType)
        {
            case FaceType.Mark:
                return new object[] { Mathf.RoundToInt(face.markDamageBonus * 100f), face.markDuration };
            case FaceType.Lightning:
                return new object[] { face.chainCount };
            case FaceType.Shield:
                return new object[] { face.barrierDuration };
            case FaceType.Smash:
                return new object[] { face.knockbackDistance };
            case FaceType.Blast:
                return new object[] { face.blastRadius };
        }
        return new object[0];
    }
}
