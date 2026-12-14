using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 판 흐름 (프로토타입 최소). 웨이브를 차례로 진행하고(WaveManager), 웨이브를 클리어할 때마다 체력을 조금 채운다.
// 마지막 웨이브를 클리어하면 클리어, 플레이어가 쓰러지면 실패. 어느 쪽이든 램프 아래에 결과를 띄우고, Enter를 누르면 씬을 처음부터 다시 연다.
// 각인소 · 보스는 아직 없어서 웨이브 사이에는 같은 자리에 "웨이브 N 클리어!"를 잠깐 띄우고 바로 다음 웨이브를 시작한다.
// Esc = 일시정지 (시간 · 조작 멈춤), 일시정지 중 Q = 게임 끄기.
public class RunManager : MonoBehaviour
{
    private const float RestartInputDelay = 1f;   // 판이 끝난 뒤 이만큼 지나야 Enter로 다시 시작 (초). 싸우던 손으로 바로 넘기지 않게
    private const float BannerTime = 2.5f;        // "웨이브 N 클리어!"를 띄워 두는 시간 (초). 다음 웨이브 첫 묶음(3초 뒤)보다 먼저 꺼짐

    [SerializeField] private WaveManager waveManager;
    [SerializeField] private TutorialManager tutorialManager;   // 조작 안내 (이동 · 치기 · 대시)가 끝나야 첫 웨이브를 시작
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerController playerController; // 일시정지 동안 조작을 끈다
    [SerializeField] private PlayerConfig playerConfig;   // 웨이브 클리어 회복량

    [Header("웨이브 (순서대로 진행, 마지막을 클리어하면 판 클리어)")]
    [SerializeField] private WaveData[] waves;

    [Header("램프 아래 글자 (Canvas/HUD_Result, 평소 꺼짐). 웨이브 클리어 · 판 결과를 띄운다")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    [Header("일시정지 화면 (Canvas/HUD_Pause, 평소 꺼짐)")]
    [SerializeField] private GameObject pausePanel;

    private bool isWaveStarted;       // 첫 웨이브를 시작했는지
    private int waveIndex;            // 지금 웨이브 (0부터)
    private float runElapsedTime;     // 판 시작 뒤 지난 시간
    private float bannerRemainTime;   // 0보다 크면 "웨이브 N 클리어!"를 띄우는 중
    private bool isRunOver;           // 판이 끝났는지 (클리어 또는 쓰러짐)
    private float overElapsedTime;    // 판이 끝난 뒤 지난 시간
    private bool isPaused;            // 일시정지 중인지

    // 화면에 보이는 웨이브 번호 (1부터) · 전체 웨이브 수. 왼쪽 위 UI_Wave가 읽는다
    public int WaveNumber => waveIndex + 1;
    public int WaveCount => waves.Length;

    // Esc 일시정지 중인지. 히트스톱(HitFeel)이 보고 일시정지 중에는 시간을 건드리지 않는다
    public bool IsPaused => isPaused;

    private void Start()
    {
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        Time.timeScale = 1f;   // 일시정지 중에 끝냈어도 새 판은 멈추지 않게
    }

    private void Update()
    {
        // 0. Esc = 일시정지. 일시정지 중에는 판 흐름도 멈춘다
        UpdatePause();
        if (isPaused)
            return;

        // 1. 판이 끝났으면 Enter를 기다렸다가 다시 시작한다
        if (isRunOver)
        {
            overElapsedTime += Time.deltaTime;
            bool isEnterPressed = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
            if (overElapsedTime >= RestartInputDelay && isEnterPressed)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // 2. 첫 웨이브는 조작 안내(이동 · 치기 · 대시)가 끝나면 시작한다. 그 전에는 판 시간도 세지 않는다
        if (isWaveStarted == false)
        {
            if (tutorialManager.IsBeforeWave)
                return;

            waveManager.StartWave(waves[0]);
            isWaveStarted = true;
        }

        runElapsedTime += Time.deltaTime;

        // 3. "웨이브 N 클리어!"는 잠깐만 보여 준다
        if (bannerRemainTime > 0f)
        {
            bannerRemainTime -= Time.deltaTime;
            if (bannerRemainTime <= 0f)
                resultPanel.SetActive(false);
        }

        // 4. 쓰러지면 실패. 마지막 적과 같은 때 쓰러져도 실패로 친다
        if (playerHealth.IsDead)
        {
            EndRun("쓰러졌습니다");
            return;
        }

        // 5. 웨이브를 클리어하면 체력을 채우고 다음 웨이브로. 마지막 웨이브였으면 판 클리어
        if (waveManager.IsWaveCleared)
        {
            if (waveIndex == waves.Length - 1)
            {
                EndRun("클리어!");
                return;
            }

            playerHealth.Heal(playerConfig.waveClearHeal);
            resultText.SetText("웨이브 " + WaveNumber + " 클리어!\n<size=50%>체력 +" + playerConfig.waveClearHeal + "</size>");
            resultPanel.SetActive(true);
            bannerRemainTime = BannerTime;

            waveIndex++;
            waveManager.StartWave(waves[waveIndex]);
        }
    }

    // 결과 글자를 띄우고 다시 시작을 기다린다. 둘째 줄은 도달한 웨이브와 걸린 시간 분:초 (예: 웨이브 3 · 4:05), 셋째 줄은 다시 시작 키
    private void EndRun(string result)
    {
        isRunOver = true;
        bannerRemainTime = 0f;   // 웨이브 클리어 글자 타이머가 결과 글자를 끄지 않게

        int minutes = (int)(runElapsedTime / 60f);
        int seconds = (int)(runElapsedTime % 60f);
        resultText.SetText(result
            + "\n<size=50%>웨이브 " + WaveNumber + " · " + minutes + ":" + seconds.ToString("00") + "</size>"
            + "\n<size=40%><color=#A6A6B3>Enter  다시 시작</color></size>");
        resultPanel.SetActive(true);
    }

    // Esc로 일시정지를 켜고 끈다. 일시정지 중에는 시간을 멈추고 조작을 끄며, Q를 누르면 게임을 끈다
    private void UpdatePause()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            isPaused = isPaused == false;
            pausePanel.SetActive(isPaused);

            if (isPaused)
                Time.timeScale = 0f;
            else
                Time.timeScale = 1f;

            // 쓰러진 뒤에는 일시정지를 풀어도 조작을 켜지 않는다
            playerController.enabled = isPaused == false && playerHealth.IsDead == false;
        }

        if (isPaused && keyboard.qKey.wasPressedThisFrame)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;   // 에디터에서는 플레이 모드를 끈다
#else
            Application.Quit();
#endif
        }
    }
}
