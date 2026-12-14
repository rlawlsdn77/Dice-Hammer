using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 왼쪽 아래 체력 패널: 맨 위 환호 게이지(금색 바, 피버 중에는 남은 시간 · 밝은 색),
// 체력 바(빨간 바 길이 = 남은 체력 비율, 글자 = 남은 체력 / 최대 체력 (+ 보호막)),
// 그 아래 대시 바(대시 쿨다운이 찬 만큼, 다 차면 밝은 색).
public class UI_Health : MonoBehaviour
{
    [Header("환호 게이지 (체력 바 위)")]
    [SerializeField] private RectTransform cheerFill;     // 오른쪽 끝을 게이지 비율만큼 당긴다
    [SerializeField] private CheerGauge cheerGauge;
    [SerializeField] private Color cheerColor = new Color(0.85f, 0.65f, 0.15f);   // 차는 중 (금색)
    [SerializeField] private Color feverColor = new Color(1f, 0.9f, 0.35f);       // 피버 중 (밝은 금색)

    [Header("체력 바")]
    // 빨간 바. 왼쪽 끝은 고정하고 오른쪽 끝(anchorMax.x)을 남은 체력 비율만큼 당긴다
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerConfig playerConfig;   // 최대 체력

    [Header("대시 바 (체력 바 아래)")]
    [SerializeField] private RectTransform dashFill;      // 오른쪽 끝을 대시 쿨다운이 찬 비율만큼 당긴다
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Color dashReadyColor = new Color(0.35f, 0.85f, 1f);      // 대시할 수 있음
    [SerializeField] private Color dashChargingColor = new Color(0.4f, 0.45f, 0.55f); // 쿨다운 중

    private Image dashFillImage;
    private Image cheerFillImage;

    private void Start()
    {
        dashFillImage = dashFill.GetComponent<Image>();
        cheerFillImage = cheerFill.GetComponent<Image>();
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
        float ratio = playerController.DashReadyRatio;
        dashFill.anchorMax = new Vector2(ratio, 1f);

        if (ratio >= 1f)
            dashFillImage.color = dashReadyColor;
        else
            dashFillImage.color = dashChargingColor;

        cheerFill.anchorMax = new Vector2(cheerGauge.GaugeRatio, 1f);
        if (cheerGauge.IsFever)
            cheerFillImage.color = feverColor;
        else
            cheerFillImage.color = cheerColor;
    }

    private void ShowHealth()
    {
        float ratio = Mathf.Clamp01(playerHealth.Health / playerConfig.maxHealth);
        healthFill.anchorMax = new Vector2(ratio, 1f);

        // 보호막(4 방패)이 있으면 숫자 뒤에 붙여 보여 준다
        string text = playerHealth.Health + " / " + playerConfig.maxHealth;
        if (playerHealth.HasBarrier)
            text = text + "   + 보호막";

        healthText.SetText(text);
    }
}
