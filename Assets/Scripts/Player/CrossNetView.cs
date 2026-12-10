using TMPro;
using UnityEngine;

// 발밑 십자 전개도에 주사위 다섯 면의 숫자를 그린다.
// PlayerDice.OnRolled를 구독해서 굴릴 때마다 다시 그린다.
public class CrossNetView : MonoBehaviour
{
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private PlayerDice playerDice;
    [SerializeField] private TMP_Text centerText;
    [SerializeField] private TMP_Text upText;
    [SerializeField] private TMP_Text rightText;
    [SerializeField] private TMP_Text downText;
    [SerializeField] private TMP_Text leftText;

    // 배율 1일 때 칸 하나의 크기 (m). 칸(DiceQuad)이 1.5m 간격으로 놓여 있음
    // 가운데 칸이 DiceUI의 원점(0, 0, 0)이고, 위 · 오른쪽 · 아래 · 왼쪽 칸이 DiceUI의 +Z · +X · -Z · -X 쪽에 있다
    private const float CellSizeAtScaleOne = 1.5f;

    private void Start()
    {
        // 칸 크기에 맞춰 십자 전체 배율을 정한다
        float scale = playerConfig.crossCellSize / CellSizeAtScaleOne;
        transform.localScale = new Vector3(scale, scale, scale);

        // 카메라도 Player 오브젝트도 돌지 않으므로(모델은 body만 돔) 처음에 한 번만 정한다
        transform.rotation = playerConfig.GetScreenRotation();
    }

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
        centerText.SetText(faces.Center.ToString());
        upText.SetText(faces.Up.ToString());
        rightText.SetText(faces.Right.ToString());
        downText.SetText(faces.Down.ToString());
        leftText.SetText(faces.Left.ToString());
    }
}
