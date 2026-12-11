using TMPro;
using UnityEngine;

// 플레이어 체력을 글자로 보여 주는 임시 UI (왼쪽 아래). 체력 · 보호막 HUD를 만들면 정리한다.
public class UI_Health : MonoBehaviour
{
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
        if (playerHealth.IsDead)
        {
            healthText.SetText("쓰러졌습니다 · 잠시 뒤 다시 시작");
            return;
        }

        healthText.SetText("체력 " + playerHealth.Health + " / " + playerConfig.maxHealth);
    }
}
