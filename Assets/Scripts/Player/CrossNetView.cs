using TMPro;
using UnityEngine;

// 발밑 십자 전개도 표시 (기획서 3-3). PlayerDice.OnRolled를 구독해서 다섯 칸의 숫자를 갱신한다.
// 아직 없는 것: 짝 색 · 면 아이콘 · 금색/은색 칸 · 가운데 칸 튀어오름 · 그리는 순서(Render Objects).
public class CrossNetView : MonoBehaviour
{
    [SerializeField] private PlayerDice playerDice;
    [SerializeField] private TMP_Text centerText;
    [SerializeField] private TMP_Text upText;
    [SerializeField] private TMP_Text rightText;
    [SerializeField] private TMP_Text downText;
    [SerializeField] private TMP_Text leftText;

    private void OnEnable()
    {
        playerDice.OnRolled += Draw;
        Draw(playerDice.Faces);   // 첫 굴림 전에도 시작 면을 보여 준다
    }

    private void OnDisable()
    {
        playerDice.OnRolled -= Draw;
    }

    private void Draw(DiceFaces faces)
    {
        centerText.SetText($"{faces.Center}");
        upText.SetText($"{faces.Up}");
        rightText.SetText($"{faces.Right}");
        downText.SetText($"{faces.Down}");
        leftText.SetText($"{faces.Left}");
    }
}
