using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 조작 안내 단계. 순서대로 진행하고, Off는 안내가 없음 (끝났거나 건너뜀)
public enum TutorialStep { Move, Swing, Dash, Face, Pair, Done, Off }

// 처음 하는 사람을 위한 조작 안내 (기획서 3-11의 최소판). 게임을 켠 뒤 첫 판에만 나온다 (다시 시작한 판에는 안 나옴).
// 이동 · 치기 · 대시는 첫 웨이브 전에(RunManager가 기다림), 면 효과 · 조합은 웨이브 1을 하면서 안내한다.
// 단계마다 직접 해 보면 다음 단계로 넘어간다. Enter를 누르면 바로 끝낸다.
public class TutorialManager : MonoBehaviour
{
    private const float MoveGoalDistance = 4f;   // 이동 단계: 이만큼 걸으면 완료 (m)
    private const float DoneShowTime = 2.5f;     // 마지막 "준비 끝!"을 보여 주는 시간 (초)

    // 이번에 게임을 켠 뒤 안내를 이미 보여 줬는지. static이라 씬을 다시 열어도 남는다
    private static bool hasShown;

    [SerializeField] private PlayerController playerController;   // 위치 · 대시 중인지
    [SerializeField] private PlayerDice playerDice;               // 굴림 · 램프
    [SerializeField] private WaveManager waveManager;             // 남은 적 수 (첫 처치를 알아냄)

    [Header("안내 패널 (Canvas/HUD_Tutorial, 평소 꺼짐)")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;

    private TutorialStep step = TutorialStep.Off;

    private Vector3 lastPosition;     // 이동 단계: 지난 프레임 위치
    private float movedDistance;      // 이동 단계: 지금까지 걸은 거리

    private DiceFaces lastFaces;                       // 굴리기 전 면 (어느 방향키를 눌렀는지 알아내려고)
    private bool[] isSwungDirection = new bool[4];     // 치기 단계: 눌러 본 방향 (Dice.Directions 순서: 위 · 오른쪽 · 아래 · 왼쪽)

    private int lastRemainCount = -1; // 면 효과 단계: 지난 프레임 남은 적 수(-1 = 웨이브 시작 전). 줄면 한 명을 쓰러뜨린 것
    private float doneElapsedTime;    // "준비 끝!"을 띄운 뒤 지난 시간

    // 첫 웨이브 전 단계(이동 · 치기 · 대시)를 하는 중이면 true. RunManager가 보고 첫 웨이브를 미룬다
    public bool IsBeforeWave => step == TutorialStep.Move || step == TutorialStep.Swing || step == TutorialStep.Dash;

    private void Start()
    {
        panel.SetActive(false);
        if (hasShown)
            return;

        hasShown = true;
        lastPosition = playerController.transform.position;
        lastFaces = playerDice.Faces;
        playerDice.OnRolled += OnDiceRolled;
        ShowStep(TutorialStep.Move);
    }

    private void OnDestroy()
    {
        playerDice.OnRolled -= OnDiceRolled;
    }

    private void Update()
    {
        if (step == TutorialStep.Off)
            return;

        // 일시정지 중(RunManager가 시간을 멈춤)에는 Enter를 눌러도 안내를 넘기지 않는다
        if (Time.timeScale == 0f)
            return;

        // 1. Enter를 누르면 안내를 바로 끝낸다 (첫 웨이브 전이면 웨이브가 바로 시작됨)
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            step = TutorialStep.Off;
            panel.SetActive(false);
            return;
        }

        // 2. 지금 단계를 해 봤는지 보고, 했으면 다음 단계를 띄운다
        if (step == TutorialStep.Move)
        {
            Vector3 moved = playerController.transform.position - lastPosition;
            moved.y = 0f;
            movedDistance += moved.magnitude;
            lastPosition = playerController.transform.position;

            if (movedDistance >= MoveGoalDistance)
                ShowStep(TutorialStep.Swing);
        }
        else if (step == TutorialStep.Swing)
        {
            if (isSwungDirection[0] && isSwungDirection[1] && isSwungDirection[2] && isSwungDirection[3])
                ShowStep(TutorialStep.Dash);
        }
        else if (step == TutorialStep.Dash)
        {
            if (playerController.IsDashing)
                ShowStep(TutorialStep.Face);
        }
        else if (step == TutorialStep.Face)
        {
            // 웨이브가 시작되면 남은 적이 -1(시작 전)에서 늘고, 적을 쓰러뜨리면 준다
            int remainCount = waveManager.RemainingEnemyCount;
            if (remainCount < lastRemainCount)
                ShowStep(TutorialStep.Pair);
            lastRemainCount = remainCount;
        }
        else if (step == TutorialStep.Pair)
        {
            // 램프가 하나라도 켜졌으면 (잭팟이 나서 다시 꺼졌어도) 완료
            PairTracker pairTracker = playerDice.PairTracker;
            if (pairTracker.IsLampOn(0) || pairTracker.IsLampOn(1) || pairTracker.IsLampOn(2) || pairTracker.IsLocked)
                ShowStep(TutorialStep.Done);
        }
        else if (step == TutorialStep.Done)
        {
            doneElapsedTime += Time.deltaTime;
            if (doneElapsedTime >= DoneShowTime)
            {
                step = TutorialStep.Off;
                panel.SetActive(false);
            }
        }
    }

    // 굴릴 때마다 (PlayerDice.OnRolled). 굴리기 전 면에서 새 가운데 숫자가 있던 칸 = 누른 방향
    private void OnDiceRolled(DiceFaces faces)
    {
        for (int i = 0; i < Dice.Directions.Length; i++)
        {
            if (Dice.FaceAt(lastFaces, Dice.Directions[i]) == faces.Center)
                isSwungDirection[i] = true;
        }
        lastFaces = faces;

        // 치기 단계면 눌러 본 화살표 색을 바로 바꿔 보여 준다
        if (step == TutorialStep.Swing)
            ShowStep(TutorialStep.Swing);
    }

    // newStep 단계의 안내 글자를 띄운다
    private void ShowStep(TutorialStep newStep)
    {
        step = newStep;
        panel.SetActive(true);

        switch (newStep)
        {
            case TutorialStep.Move:
                titleText.SetText("1 / 5   이동");
                bodyText.SetText("<b>WASD</b>로 움직이세요.\n마지막으로 움직인 방향으로 해머를 휘두릅니다.\n바닥의 노란 부채꼴이 공격 범위입니다.");
                break;

            case TutorialStep.Swing:
                // 눌러 본 방향은 금색, 아직 안 누른 방향은 회색 (Dice.Directions 순서)
                string[] arrowNames = { "↑", "→", "↓", "←" };
                string arrows = "";
                for (int i = 0; i < arrowNames.Length; i++)
                {
                    if (isSwungDirection[i])
                        arrows = arrows + "<color=#FFCC33>" + arrowNames[i] + "</color>  ";
                    else
                        arrows = arrows + "<color=#6B6E78>" + arrowNames[i] + "</color>  ";
                }
                titleText.SetText("2 / 5   치기");
                bodyText.SetText("<b>방향키</b> = 발밑 십자에서 <b>그 방향 칸의 숫자</b>로 치기\n해머는 바라보는 쪽으로 휘두르고, 친 숫자는 가운데로 옵니다.\n네 방향을 다 눌러 보세요:   " + arrows);
                break;

            case TutorialStep.Dash:
                titleText.SetText("3 / 5   대시");
                bodyText.SetText("<b>Space</b>로 대시합니다. 대시하는 동안 적을 통과하고 맞지 않습니다.\n적은 앞에 빨간 원을 그리고, 원이 다 차면 내려칩니다.\n그 전에 원 밖으로 피하세요.");
                break;

            case TutorialStep.Face:
                titleText.SetText("4 / 5   면 효과");
                bodyText.SetText("적이 옵니다! 바라보는 쪽 적을 쳐서 한 명 쓰러뜨려 보세요.\n숫자마다 효과가 다릅니다.\n<b>오른쪽 위 면 효과 표</b>에서 언제든 다시 볼 수 있어요.");
                break;

            case TutorialStep.Pair:
                titleText.SetText("5 / 5   조합");
                bodyText.SetText("위쪽 램프 3칸 = 이번 판의 짝입니다.\n<b>두 번 전에 친 숫자</b>와 <b>지금 친 숫자</b>가 짝이면 램프가 켜집니다.\n<b>금색 테두리 칸</b>으로 쳐서 적을 맞히면 바로 켜져요. 3칸을 다 켜면 잭팟!");
                break;

            case TutorialStep.Done:
                titleText.SetText("준비 끝!");
                bodyText.SetText("웨이브 6까지 버티면 클리어입니다.\n웨이브를 넘길 때마다 체력이 조금 찹니다.\n<b>Esc</b>로 일시정지 · 게임 끄기");
                doneElapsedTime = 0f;
                break;
        }
    }
}
