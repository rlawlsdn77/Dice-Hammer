using TMPro;
using UnityEngine;

// 발밑 십자 전개도에 주사위 다섯 면의 숫자를 쓰고, 칸을 그 면의 색으로 칠한다.
// PlayerDice.OnRolled를 구독해서 굴릴 때마다 다시 그린다.
// 플레이 중에는 네 칸 중 '지금 치면 조합 완성'인 칸(금색 칸)에 금색 테두리를 깜빡인다.
// [ExecuteAlways]: 에디터에서도 Start · OnEnable이 불려서, 플레이 전에도 시작 면(Dice.Start)의 숫자와 색이 보인다
// (OnValidate만으로는 안 됨: 씬을 여는 중에 불려서 쓴 숫자를 저장된 글자가 다시 덮어씀)
[ExecuteAlways]
public class CrossNetView : MonoBehaviour
{
    // 배율 1일 때 칸 하나의 크기 (m). 칸(Cell_*)이 1.5m 간격으로 놓여 있음
    // 가운데 칸이 CrossNet의 원점(0, 0, 0)이고, 위 · 오른쪽 · 아래 · 왼쪽 칸이 CrossNet의 +Z · +X · -Z · -X 쪽에 있다
    private const float CellSizeAtScaleOne = 1.5f;

    // 금색 테두리 깜빡임: 0.5초마다 앞 0.35초는 보이고 뒤 0.15초는 꺼짐 (꺼진 시간을 짧게 해서 읽기 쉽게)
    private const float GoldBlinkCycle = 0.5f;
    private const float GoldBlinkOnTime = 0.35f;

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

    [Header("금색 칸 테두리 (Dice.Directions 순서: 위 · 오른쪽 · 아래 · 왼쪽)")]
    // 칸마다 자식 GoldFrame (Mat_GoldFrame). 금색 칸일 때만 켠다
    [SerializeField] private Renderer[] goldFrames;

    // 다음 스윙과 짝을 이룰 '두 번 전 면'. 굴릴 때 정하고, 첫 굴림 전에는 0(없음 = 금색 칸 없음)
    private int twoAgoPip;

    private readonly bool[] isGold = new bool[4];   // 네 칸이 금색 칸인지 (Dice.Directions 순서)

    private MaterialPropertyBlock cellBlock;        // 칸 색을 넣는 블록 (칸 5개가 같이 씀. SetPropertyBlock이 값을 복사해 감)

    private void Start()
    {
        // 칸 크기에 맞춰 십자 전체 배율을 정한다
        float scale = playerConfig.crossCellSize / CellSizeAtScaleOne;
        transform.localScale = new Vector3(scale, scale, scale);
    }

    private void OnEnable()
    {
        playerDice.OnRolled += OnDiceRolled;
        Draw(playerDice.Faces);   // 첫 굴림 전에도 시작 면을 보여 준다
    }

    private void OnDisable()
    {
        playerDice.OnRolled -= OnDiceRolled;
    }

    // 굴릴 때(스윙 시작). 조합 기록은 판정이 끝날 때 바뀌므로 지금은 아직 이번 스윙 전 그대로다.
    // 그래서 PreviousPip(지난 스윙에 친 면)이 다음 스윙의 '두 번 전 면'이 된다 (판정이 끝난 뒤의 previousPreviousPip와 같은 값)
    private void OnDiceRolled(DiceFaces faces)
    {
        twoAgoPip = playerDice.PairTracker.PreviousPip;
        Draw(faces);
    }

    private void Update()
    {
        // 편집 중에는 PairTracker가 없어서 금색 칸을 그리지 않는다 ([ExecuteAlways]라 편집 중에도 불림)
        if (Application.isPlaying == false)
            return;

        // 1. 금색 칸 찾기. 램프 켜짐 · 잭팟 잠금이 굴림과 상관없이 바뀌므로 매 프레임 본다
        playerDice.PairTracker.GetGoldCells(playerDice.Faces, twoAgoPip, isGold);

        // 2. 금색 칸만 테두리를 켜고 깜빡인다
        float blinkTime = Time.time % GoldBlinkCycle;
        bool isBlinkOn = blinkTime < GoldBlinkOnTime;
        for (int i = 0; i < goldFrames.Length; i++)
            goldFrames[i].enabled = isGold[i] && isBlinkOn;
    }

    // 면 숫자(1 ~ 6)의 색. 면 효과 표(UI_FaceGuide)도 같은 색을 쓴다
    public Color GetFaceColor(int pip)
    {
        return faceColors[pip - 1];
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

        // 편집 중(OnValidate)에는 Awake보다 먼저 불릴 수 있어서 처음 쓸 때 만든다
        if (cellBlock == null)
            cellBlock = new MaterialPropertyBlock();

        cellBlock.SetColor("_BaseColor", faceColors[pip - 1]);
        cell.SetPropertyBlock(cellBlock);
    }
}
