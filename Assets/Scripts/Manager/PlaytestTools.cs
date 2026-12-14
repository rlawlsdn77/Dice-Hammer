using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 플레이테스트 도구.
// 1. 일시정지 중 1 · 2 키로 테스트 설정을 바꾼다: 1 = 화면 세로 (기본 ↔ altViewHeight), 2 = 스윙 쿨다운 (기본 ↔ altSwingCooldown).
//    설정은 다시 시작해도 남고(게임을 끄면 기본으로), 일시정지 화면에 지금 값을 보여 준다.
// 2. 개발 키 (에디터 · 개발 빌드에만): F1 웨이브 넘기기 · F2 무적 · F3 환호 가득 · F4 잭팟 · F5 칩 +devChips. 판 중에 한 번이라도 쓰면 플레이 기록에 남는다.
public class PlaytestTools : MonoBehaviour
{
    // 다시 시작(씬을 다시 열기)해도 남는 테스트 설정
    private static bool useAltViewHeight;
    private static bool useAltSwingCooldown;

    [SerializeField] private PlaytestConfig playtestConfig;
    [SerializeField] private PlayerConfig playerConfig;   // 기본 화면 세로
    [SerializeField] private SwingConfig swingConfig;     // 기본 스윙 쿨다운
    [SerializeField] private TextData textData;
    [SerializeField] private RunManager runManager;       // 일시정지 중인지
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private PlayerSwing playerSwing;
    [SerializeField] private TMP_Text settingsText;       // 일시정지 화면의 테스트 설정 글자 (HUD_Pause/Panel/Settings)

    [Header("개발 키 대상")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private CheerGauge cheerGauge;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private ChipWallet chipWallet;

    // 지금 테스트 설정 값. 플레이 기록이 읽는다
    public float ViewHeight => useAltViewHeight ? playtestConfig.altViewHeight : playerConfig.viewHeight;
    public float SwingCooldown => useAltSwingCooldown ? playtestConfig.altSwingCooldown : swingConfig.swingCooldown;

    // 이번 판에 개발 키를 한 번이라도 썼는지
    public bool HasUsedDevKeys { get; private set; }

    private void Start()
    {
        ApplySettings();
    }

    private void Update()
    {
        UpdateSettingKeys();
        UpdateDevKeys();
    }

    // 일시정지 중에만: 1 = 화면 세로, 2 = 스윙 쿨다운 바꾸기
    private void UpdateSettingKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || runManager.IsPaused == false)
            return;

        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            useAltViewHeight = useAltViewHeight == false;
            ApplySettings();
        }
        if (keyboard.digit2Key.wasPressedThisFrame)
        {
            useAltSwingCooldown = useAltSwingCooldown == false;
            ApplySettings();
        }
    }

    // 지금 설정을 카메라 · 스윙에 넣고 일시정지 화면 글자를 다시 쓴다
    private void ApplySettings()
    {
        cameraFollow.SetViewHeight(ViewHeight);
        playerSwing.SetSwingCooldown(SwingCooldown);
        ShowSettings();
    }

    private void ShowSettings()
    {
        string text = string.Format(textData.playtestSettingsFormat, ViewHeight, SwingCooldown);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        string invincible = textData.devOff;
        if (playerHealth.IsInvincibleForTest)
            invincible = textData.devOn;
        text = text + "\n" + string.Format(textData.devKeysFormat, invincible);
#endif
        settingsText.SetText(text);
    }

    // 개발 키 (일시정지 중에는 안 받음). 빌드에서 개발 빌드가 아니면 빈 함수
    private void UpdateDevKeys()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || runManager.IsPaused)
            return;

        if (keyboard.f1Key.wasPressedThisFrame)
        {
            waveManager.SkipWaveForTest();
            HasUsedDevKeys = true;
        }
        if (keyboard.f2Key.wasPressedThisFrame)
        {
            playerHealth.IsInvincibleForTest = playerHealth.IsInvincibleForTest == false;
            HasUsedDevKeys = true;
            ShowSettings();
        }
        if (keyboard.f3Key.wasPressedThisFrame)
        {
            cheerGauge.FillForTest();
            HasUsedDevKeys = true;
        }
        if (keyboard.f4Key.wasPressedThisFrame)
        {
            playerSwing.ForceJackpotForTest(playerController.Facing);
            HasUsedDevKeys = true;
        }
        if (keyboard.f5Key.wasPressedThisFrame)
        {
            chipWallet.Add(playtestConfig.devChips);
            HasUsedDevKeys = true;
        }
#endif
    }
}
