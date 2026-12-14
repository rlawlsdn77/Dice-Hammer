using TMPro;
using UnityEngine;

// 발밑 십자 전개도에 주사위 다섯 면의 숫자 · 아이콘을 쓰고, 칸을 그 면의 색으로 칠한다 (색 · 아이콘은 FaceData).
// PlayerDice.OnRolled를 구독해서 굴릴 때마다 다시 그린다.
// 플레이 중에는 네 칸 중 '지금 치면 조합 완성'인 칸(금색 칸)에 금색 테두리를 깜빡인다.
// [ExecuteAlways]: 에디터에서도 OnEnable이 불려서, 플레이 전에도 시작 면(Dice.Start)의 숫자와 색이 보인다
// (OnValidate만으로는 안 됨: 씬을 여는 중에 불려서 쓴 숫자를 저장된 글자가 다시 덮어씀)
// 십자 크기(칸 크기)는 편집 중에 미리 맞춰 둔다 (Bake). 깜빡임 시간은 FeedbackConfig.
[ExecuteAlways]
public class CrossNetView : MonoBehaviour, IBakeable
{
    [SerializeField] private PlayerConfig playerConfig;     // 칸 크기
    [SerializeField] private FeedbackConfig feedbackConfig; // 금색 칸 깜빡임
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

    [Header("칸 아이콘 (숫자 아래 작은 흰 그림)")]
    [SerializeField] private SpriteRenderer centerIcon;
    [SerializeField] private SpriteRenderer upIcon;
    [SerializeField] private SpriteRenderer rightIcon;
    [SerializeField] private SpriteRenderer downIcon;
    [SerializeField] private SpriteRenderer leftIcon;

    // 면 6개의 색 · 아이콘 (1 ~ 6 순서)
    [SerializeField] private FaceData[] faceDatas;

    [Header("금색 칸 테두리 (Dice.Directions 순서: 위 · 오른쪽 · 아래 · 왼쪽)")]
    // 칸마다 자식 GoldFrame (Mat_GoldFrame). 금색 칸일 때만 켠다
    [SerializeField] private Renderer[] goldFrames;

    // 다음 스윙과 짝을 이룰 '두 번 전 면'. 굴릴 때 정하고, 첫 굴림 전에는 0(없음 = 금색 칸 없음)
    private int twoAgoPip;

    private readonly bool[] isGold = new bool[4];   // 네 칸이 금색 칸인지 (Dice.Directions 순서)

    private MaterialPropertyBlock cellBlock;        // 칸 색을 넣는 블록 (칸 5개가 같이 씀. SetPropertyBlock이 값을 복사해 감)

    // 편집 중: 칸 크기에 맞춰 십자 전체 배율을 정한다. 배율 1일 때 칸 크기 = 가운데 칸과 위 칸 사이 거리
    public void Bake()
    {
#if UNITY_EDITOR
        float cellSizeAtScaleOne = Vector3.Distance(centerCell.transform.localPosition, upCell.transform.localPosition);
        float scale = playerConfig.crossCellSize / cellSizeAtScaleOne;
        BakeUtility.SetLocalScale(transform, new Vector3(scale, scale, scale));
#endif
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
        float blinkTime = Time.time % feedbackConfig.goldBlinkCycle;
        bool isBlinkOn = blinkTime < feedbackConfig.goldBlinkOnTime;
        for (int i = 0; i < goldFrames.Length; i++)
            goldFrames[i].enabled = isGold[i] && isBlinkOn;
    }

    private void Draw(DiceFaces faces)
    {
        // 편집 중 컴포넌트를 막 붙여서 면 데이터가 아직 안 들어왔으면 그리지 않는다
        if (faceDatas == null || faceDatas.Length < 6)
            return;

        DrawCell(centerText, centerCell, centerIcon, faces.Center);
        DrawCell(upText, upCell, upIcon, faces.Up);
        DrawCell(rightText, rightCell, rightIcon, faces.Right);
        DrawCell(downText, downCell, downIcon, faces.Down);
        DrawCell(leftText, leftCell, leftIcon, faces.Left);
    }

    // 칸 하나에 면 숫자 · 아이콘을 쓰고, 칸을 그 면의 색으로 칠한다
    // 색은 재질 사본을 만들지 않게 MaterialPropertyBlock으로 이 칸에만 넣는다
    private void DrawCell(TMP_Text text, Renderer cell, SpriteRenderer icon, int pip)
    {
        FaceData face = faceDatas[pip - 1];
        text.SetText(pip.ToString());
        icon.sprite = face.faceIcon;

        // 편집 중(OnValidate)에는 Awake보다 먼저 불릴 수 있어서 처음 쓸 때 만든다
        if (cellBlock == null)
            cellBlock = new MaterialPropertyBlock();

        cellBlock.SetColor("_BaseColor", face.faceColor);
        cell.SetPropertyBlock(cellBlock);
    }
}
