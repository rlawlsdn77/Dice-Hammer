using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 면별 효과 표 (화면 오른쪽 위). 판 내내 떠 있어서 숫자마다 무슨 효과인지 언제든 다시 볼 수 있다.
// 줄마다 면 색 칸(발밑 십자와 같은 색 · 숫자 · 아이콘) + 효과 이름 + 짧은 설명. 색 · 아이콘 · 설명의 수치는 FaceData에서 읽는다.
public class UI_FaceGuide : MonoBehaviour
{
    // 면 효과 이름 (면 숫자 1 ~ 6 순서, 조작 안내와 같은 이름)
    private static readonly string[] FaceNames = { "표식", "연타", "번개", "보호막", "넉백", "폭발" };

    // 표 한 줄 = 면 하나
    [System.Serializable]
    public class FaceRow
    {
        public Image colorBox;      // 면 색 칸 (안에 숫자 · 아이콘)
        public Image icon;          // 칸 안 숫자 오른쪽의 흰 아이콘
        public TMP_Text infoText;   // 효과 이름 + 설명
    }

    [SerializeField] private FaceData[] faceDatas;        // 면 6개의 수치 (1 ~ 6 순서)
    [SerializeField] private FaceRow[] rows;              // 표 6줄 (1 ~ 6 순서)

    private void Start()
    {
        for (int i = 0; i < rows.Length; i++)
        {
            FaceData face = faceDatas[i];
            rows[i].colorBox.color = face.faceColor;
            rows[i].icon.sprite = face.faceIcon;

            // 이름은 굵게, 설명은 회색으로 같은 자리(pos)에서 시작해 줄을 맞춘다
            string description = GetDescription(face);
            rows[i].infoText.SetText("<b>" + FaceNames[face.pip - 1] + "</b><pos=92><color=#A6A6B3><size=20>" + description + "</size></color>");
        }
    }

    // 면 효과 한 줄 설명. 수치는 FaceData 값 그대로
    private string GetDescription(FaceData face)
    {
        switch (face.faceType)
        {
            case FaceType.Mark:
                int bonusPercent = Mathf.RoundToInt(face.markDamageBonus * 100f);
                return "받는 피해 +" + bonusPercent + "% · " + face.markDuration + "초";
            case FaceType.Combo:
                return "두 번 때림";
            case FaceType.Lightning:
                return "근처 적 " + face.chainCount + "명에게 옮겨 감";
            case FaceType.Shield:
                return "공격 1번 막음 · " + face.barrierDuration + "초";
            case FaceType.Smash:
                return face.knockbackDistance + "m 밀어냄";
            case FaceType.Blast:
                return "앞쪽 원 범위 (반지름 " + face.blastRadius + "m)";
        }
        return "";
    }
}
