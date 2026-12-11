using TMPro;
using UnityEngine;

// 발밑 십자 전개도에 주사위 다섯 면의 숫자를 쓰고, 칸을 그 면의 색으로 칠한다.
// PlayerDice.OnRolled를 구독해서 굴릴 때마다 다시 그린다.
// [ExecuteAlways]: 에디터에서도 Start · OnEnable이 불려서, 플레이 전에도 시작 면(Dice.Start)의 숫자와 색이 보인다
// (OnValidate만으로는 안 됨: 씬을 여는 중에 불려서 쓴 숫자를 저장된 글자가 다시 덮어씀)
[ExecuteAlways]
public class CrossNetView : MonoBehaviour
{
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private PlayerDice playerDice;
    [SerializeField] private TMP_Text centerText;
    [SerializeField] private TMP_Text upText;
    [SerializeField] private TMP_Text rightText;
    [SerializeField] private TMP_Text downText;
    [SerializeField] private TMP_Text leftText;

    [Header("칸 (면 색을 칠할 바닥 사각형)")]
    [SerializeField] private Renderer centerCell;
    [SerializeField] private Renderer upCell;
    [SerializeField] private Renderer rightCell;
    [SerializeField] private Renderer downCell;
    [SerializeField] private Renderer leftCell;

    [Header("면 색 (1 ~ 6 순서)")]
    // 1 빨강 · 2 주황 · 3 하늘 · 4 남색 · 5 분홍 · 6 모래. 바닥 초록 · 금색 칸과 겹치지 않게 초록 · 노랑은 안 쓴다
    [SerializeField] private Color[] faceColors =
    {
        new Color(0.85f, 0.2f, 0.2f),
        new Color(0.95f, 0.5f, 0.15f),
        new Color(0.3f, 0.7f, 0.9f),
        new Color(0.2f, 0.25f, 0.6f),
        new Color(0.9f, 0.4f, 0.65f),
        new Color(0.8f, 0.7f, 0.5f),
    };

    // 배율 1일 때 칸 하나의 크기 (m). 칸(Cell_*)이 1.5m 간격으로 놓여 있음
    // 가운데 칸이 CrossNet의 원점(0, 0, 0)이고, 위 · 오른쪽 · 아래 · 왼쪽 칸이 CrossNet의 +Z · +X · -Z · -X 쪽에 있다
    private const float CellSizeAtScaleOne = 1.5f;

    private void Start()
    {
        // 칸 크기에 맞춰 십자 전체 배율을 정한다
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

    // Inspector 값(면 색 등)을 바꾸면 바로 다시 그린다
    private void OnValidate()
    {
        Draw(playerDice.Faces);
    }

    private void Draw(DiceFaces faces)
    {
        DrawCell(centerText, centerCell, faces.Center);
        DrawCell(upText, upCell, faces.Up);
        DrawCell(rightText, rightCell, faces.Right);
        DrawCell(downText, downCell, faces.Down);
        DrawCell(leftText, leftCell, faces.Left);
    }

    // 칸 하나에 면 숫자를 쓰고, 칸을 그 면의 색으로 칠한다
    // 색은 재질 사본을 만들지 않게 MaterialPropertyBlock으로 이 칸에만 넣는다
    private void DrawCell(TMP_Text text, Renderer cell, int pip)
    {
        text.SetText(pip.ToString());

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", faceColors[pip - 1]);
        cell.SetPropertyBlock(block);
    }
}
