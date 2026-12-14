using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 왼쪽 아래 체력 패널: 맨 위 환호 게이지(금색 바, 피버 중에는 남은 시간 · 밝은 색),
// 체력 바(빨간 바 길이 = 남은 체력 비율, 글자 = 남은 체력 / 최대 체력 (+ 보호막)),
// 그 아래 대시 바(대시 쿨다운이 찬 만큼, 다 차면 밝은 색). 색은 FeedbackConfig.
public class UI_Health : MonoBehaviour, IBakeable
{
    [SerializeField] private FeedbackConfig feedbackConfig;
    [SerializeField] private TextData textData;

    [Header("환호 게이지 (체력 바 위)")]
    [SerializeField] private RectTransform cheerFill;     // 오른쪽 끝을 게이지 비율만큼 당긴다
    [SerializeField] private CheerGauge cheerGauge;

    [Header("체력 바")]
    // 빨간 바. 왼쪽 끝은 고정하고 오른쪽 끝(anchorMax.x)을 남은 체력 비율만큼 당긴다
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerConfig playerConfig;   // 최대 체력

    [Header("대시 바 (체력 바 아래)")]
    [SerializeField] private RectTransform dashFill;      // 오른쪽 끝을 대시 쿨다운이 찬 비율만큼 당긴다
    [SerializeField] private PlayerController playerController;

    [Header("편집 중에 채움 (Bake)")]
    [SerializeField] private Image dashFillImage;
    [SerializeField] private Image cheerFillImage;

    // 편집 중: 색을 바꿀 바 그림을 찾아 둔다
    public void Bake()
    {
#if UNITY_EDITOR
        Image dashImage = dashFill.GetComponent<Image>();
        Image cheerImage = cheerFill.GetComponent<Image>();
        if (dashFillImage == dashImage && cheerFillImage == cheerImage)
            return;

        BakeUtility.Record(this);
        dashFillImage = dashImage;
        cheerFillImage = cheerImage;
        BakeUtility.Done(this);
#endif
    }

    private void Start()
    {
        ShowHealth();
        // 체력이 바뀌면 다시 그린다
        playerHealth.OnHealthChanged += ShowHealth;
    }

    private void OnDestroy()
    {
        playerHealth.OnHealthChanged -= ShowHealth;
    }

    // 대시 바 · 환호 게이지는 매 프레임 바뀌므로 Update에서 그린다
    private void Update()
    {
        ShowDash();
        ShowCheer();
    }

    private void ShowDash()
    {
        float ratio = playerController.DashReadyRatio;
        dashFill.anchorMax = new Vector2(ratio, 1f);

        if (ratio >= 1f)
            dashFillImage.color = feedbackConfig.dashReadyColor;
        else
            dashFillImage.color = feedbackConfig.dashChargingColor;
    }

    private void ShowCheer()
    {
        cheerFill.anchorMax = new Vector2(cheerGauge.GaugeRatio, 1f);
        if (cheerGauge.IsFever)
            cheerFillImage.color = feedbackConfig.feverBarColor;
        else
            cheerFillImage.color = feedbackConfig.cheerColor;
    }

    private void ShowHealth()
    {
        float ratio = Mathf.Clamp01(playerHealth.Health / playerConfig.maxHealth);
        healthFill.anchorMax = new Vector2(ratio, 1f);

        // 보호막(4 방패)이 있으면 숫자 뒤에 붙여 보여 준다
        string text = playerHealth.Health + " / " + playerConfig.maxHealth;
        if (playerHealth.HasBarrier)
            text = text + textData.barrierSuffix;

        healthText.SetText(text);
    }
}
