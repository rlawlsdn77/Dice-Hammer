using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 판이 끝난 까닭
public enum RunResult { Clear, Dead, Quit }

// 판 흐름. 웨이브를 차례로 진행하고(WaveManager), 웨이브를 클리어할 때마다 체력을 조금 채우고 클리어 칩을 준다.
// 마지막 웨이브를 클리어하면 클리어, 플레이어가 쓰러지면 실패. 어느 쪽이든 램프 아래에 결과를 띄우고, Enter를 누르면 씬을 처음부터 다시 연다.
// 웨이브 사이: 같은 자리에 "웨이브 N 클리어!"를 잠깐 띄운 뒤 각인소(UI_EngraveShop)를 열고, 닫으면 다음 웨이브를 시작한다.
// Esc = 일시정지 (시간 · 조작 멈춤), 일시정지 중 Q = 게임 끄기. 웨이브 구성은 RunData, 글자는 TextData.
// 시간 멈춤(Time.timeScale)은 여기서만 바꾼다: 일시정지 · 각인소 · 히트스톱(HitFeel) 중이면 0.
// 웨이브 클리어 · 판 끝을 이벤트로 알린다 (플레이 기록 PlayLog가 받음).
public class RunManager : MonoBehaviour
{
    [SerializeField] private TextData textData;
    [SerializeField] private FeedbackConfig feedbackConfig;   // 클리어 글자 시간 · 다시 시작 입력 대기
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private TutorialManager tutorialManager;   // 조작 안내 (이동 · 치기 · 대시)가 끝나야 첫 웨이브를 시작
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerController playerController; // 일시정지 동안 조작을 끈다
    [SerializeField] private PlayerConfig playerConfig;   // 웨이브 클리어 회복량
    [SerializeField] private HitFeel hitFeel;             // 히트스톱 중인지
    [SerializeField] private ChipWallet chipWallet;       // 클리어 칩
    [SerializeField] private UI_EngraveShop engraveShop;  // 웨이브 사이 각인소

    [Header("판 구성 (RunData_Normal = 웨이브 6개, RunData_Short = 테스트용 짧은 판)")]
    [SerializeField] private RunData runData;

    [Header("램프 아래 글자 (Canvas/HUD_Result, 평소 꺼짐). 웨이브 클리어 · 판 결과를 띄운다")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    [Header("일시정지 화면 (Canvas/HUD_Pause, 평소 꺼짐)")]
    [SerializeField] private GameObject pausePanel;

    private bool isWaveStarted;       // 첫 웨이브를 시작했는지
    private int waveIndex;            // 지금 웨이브 (0부터)
    private float runElapsedTime;     // 판 시작 뒤 지난 시간 (첫 웨이브부터)
    private float waveElapsedTime;    // 지금 웨이브 시작 뒤 지난 시간
    private float bannerRemainTime;   // 0보다 크면 "웨이브 N 클리어!"를 띄우는 중
    private bool isRunOver;           // 판이 끝났는지 (클리어 또는 쓰러짐)
    private float overElapsedTime;    // 판이 끝난 뒤 지난 시간
    private bool isPaused;            // 일시정지 중인지
    private bool isBetweenWaves;      // 웨이브를 클리어하고 다음 웨이브 전 (클리어 글자 → 각인소)
    private bool isShopOpened;        // 이번 웨이브 사이에 각인소를 열었는지

    // 화면에 보이는 웨이브 번호 (1부터) · 전체 웨이브 수. 왼쪽 위 UI_Wave가 읽는다
    public int WaveNumber => waveIndex + 1;
    public int WaveCount => runData.waves.Length;

    // Esc 일시정지 중인지. 히트스톱(HitFeel) · 조작 안내가 보고 일시정지 중에는 멈추지 않거나 넘기지 않는다
    public bool IsPaused => isPaused;

    // 판 이름 · 걸린 시간 · 도달한 웨이브 (첫 웨이브 전이면 0). 플레이 기록이 읽는다
    public string RunName => runData.displayName;
    public float RunElapsedTime => runElapsedTime;
    public int ReachedWave => isWaveStarted ? WaveNumber : 0;

    // 웨이브를 클리어할 때마다 (웨이브 번호, 걸린 시간 초). 마지막 웨이브도 포함
    public event Action<int, float> OnWaveCleared;

    // 판이 끝날 때 한 번 (클리어 · 쓰러짐 · Q로 끔)
    public event Action<RunResult> OnRunEnded;

    private void Start()
    {
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        Time.timeScale = 1f;   // 일시정지 중에 끝냈어도 새 판은 멈추지 않게
    }

    // 이번 프레임에 정해진 일시정지 · 히트스톱으로 시간을 멈추거나 흐르게 한다 (다른 스크립트의 Update가 다 끝난 뒤)
    private void LateUpdate()
    {
        ApplyTimeScale();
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
            if (overElapsedTime >= feedbackConfig.restartInputDelay && isEnterPressed)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // 2. 첫 웨이브는 조작 안내(이동 · 치기 · 대시)가 끝나면 시작한다. 그 전에는 판 시간도 세지 않는다
        if (isWaveStarted == false)
        {
            if (tutorialManager.IsBeforeWave)
                return;

            waveManager.StartWave(runData.waves[0]);
            isWaveStarted = true;
        }

        runElapsedTime += Time.deltaTime;
        waveElapsedTime += Time.deltaTime;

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
            EndRun(textData.runFailed, RunResult.Dead);
            return;
        }

        // 5. 웨이브 사이 (클리어 글자 → 각인소 → 다음 웨이브)
        if (isBetweenWaves)
        {
            UpdateBetweenWaves();
            return;
        }

        // 6. 웨이브를 클리어하면 체력 · 칩을 받고 각인소로. 마지막 웨이브였으면 판 클리어
        if (waveManager.IsWaveCleared)
        {
            OnWaveCleared?.Invoke(WaveNumber, waveElapsedTime);
            if (waveIndex == runData.waves.Length - 1)
            {
                EndRun(textData.runCleared, RunResult.Clear);
                return;
            }

            int clearChips = runData.waves[waveIndex].clearChips;
            playerHealth.Heal(playerConfig.waveClearHeal);
            chipWallet.Add(clearChips);
            resultText.SetText(string.Format(textData.waveClearedFormat, WaveNumber, playerConfig.waveClearHeal, clearChips));
            resultPanel.SetActive(true);
            bannerRemainTime = feedbackConfig.waveClearBannerTime;

            isBetweenWaves = true;
            isShopOpened = false;
        }
    }

    // 웨이브 사이: 클리어 글자가 꺼지면 각인소를 열고(조작 끔), 닫히면 다음 웨이브를 시작한다
    private void UpdateBetweenWaves()
    {
        if (engraveShop.IsOpen)
            return;

        if (isShopOpened == false)
        {
            if (bannerRemainTime > 0f)
                return;

            engraveShop.Open();
            isShopOpened = true;
            playerController.enabled = false;
            return;
        }

        isBetweenWaves = false;
        playerController.enabled = true;
        waveIndex++;
        waveElapsedTime = 0f;
        waveManager.StartWave(runData.waves[waveIndex]);
    }

    // 결과 글자를 띄우고 다시 시작을 기다린다. 둘째 줄은 도달한 웨이브와 걸린 시간 분:초 (예: 웨이브 3 · 4:05), 셋째 줄은 다시 시작 키
    private void EndRun(string result, RunResult runResult)
    {
        isRunOver = true;
        OnRunEnded?.Invoke(runResult);
        bannerRemainTime = 0f;   // 웨이브 클리어 글자 타이머가 결과 글자를 끄지 않게

        int minutes = (int)(runElapsedTime / 60f);
        int seconds = (int)(runElapsedTime % 60f);
        resultText.SetText(result
            + "\n" + string.Format(textData.runSummaryFormat, WaveNumber, minutes, seconds)
            + "\n" + textData.restartHint);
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

            // 쓰러진 뒤 · 각인소 중에는 일시정지를 풀어도 조작을 켜지 않는다
            playerController.enabled = isPaused == false && playerHealth.IsDead == false && engraveShop.IsOpen == false;
        }

        if (isPaused && keyboard.qKey.wasPressedThisFrame)
        {
            // 판 중간에 끄면 그것도 판 끝으로 알린다 (이미 끝난 판은 알렸으므로 빼고)
            if (isRunOver == false)
            {
                isRunOver = true;
                OnRunEnded?.Invoke(RunResult.Quit);
            }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;   // 에디터에서는 플레이 모드를 끈다
#else
            Application.Quit();
#endif
        }
    }

    // 일시정지 · 각인소 · 히트스톱 중이면 시간을 멈춘다
    private void ApplyTimeScale()
    {
        float timeScale = 1f;
        if (isPaused || engraveShop.IsOpen || hitFeel.IsStopping)
            timeScale = 0f;

        if (Time.timeScale != timeScale)
            Time.timeScale = timeScale;
    }
}
