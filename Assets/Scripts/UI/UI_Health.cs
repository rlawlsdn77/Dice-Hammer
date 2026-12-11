using TMPro;
using UnityEngine;

// 플레이어 체력 바 (왼쪽 아래). 빨간 바 길이 = 남은 체력 비율, 바 아래 글자 = 남은 체력 / 최대 체력
public class UI_Health : MonoBehaviour
{
    // 빨간 바. 왼쪽 끝은 고정하고 오른쪽 끝(anchorMax.x)을 남은 체력 비율만큼 당긴다
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerConfig playerConfig;   // 최대 체력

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

    private void ShowHealth()
    {
        float ratio = Mathf.Clamp01(playerHealth.Health / playerConfig.maxHealth);
        healthFill.anchorMax = new Vector2(ratio, 1f);

        if (playerHealth.IsDead)
        {
            healthText.SetText("쓰러졌습니다 · 잠시 뒤 다시 시작");
            return;
        }

        healthText.SetText(playerHealth.Health + " / " + playerConfig.maxHealth);
    }
}
