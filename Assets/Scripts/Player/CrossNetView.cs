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

    // 배율 1일 때 칸 하나의 크기 (m). DiceQuad가 1.5m 간격으로 놓여 있음
    private const float CellSizeAtScaleOne = 1.5f;

    private void Start()
    {
        // 칸 크기는 PlayerConfig.crossCellSize(0.8m)에서 읽어 배율로 맞춘다 (기획서 3-3).
        // PlayerConfig는 같은 오브젝트(Player)의 PlayerController가 들고 있는 것을 쓴다.
        // 설정 '작게'(0.6m)는 설정 화면을 만들 때 crossCellSizeSmall로 바꿔 넣는다.
        // 주의: 지금 DiceUI의 피벗이 가운데 칸이 아니라서, 0.8이 아닌 값을 쓰면 십자가 발밑에서 밀린다.
        //       그 전에 가운데 칸이 DiceUI 원점(0, 0, 0)에 오도록 자식 위치를 정리할 것.
        PlayerConfig playerConfig = playerDice.GetComponent<PlayerController>().playerConfig;
        float scale = playerConfig.crossCellSize / CellSizeAtScaleOne;
        transform.localScale = new Vector3(scale, scale, scale);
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
