using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 플레이어 체력 · 피격 · 쓰러짐.
// 맞은 직후와 대시 시작 직후에는 무적이고(맞은 뒤 무적 동안 몸이 빨갛게 깜빡임),
// 체력이 0이 되면 조작을 끄고 잠시 뒤 씬을 다시 시작한다.
public class PlayerHealth : MonoBehaviour
{
    // 쓰러진 뒤 다시 시작할 때까지 (초). 결과 화면을 만들기 전 임시
    private const float RestartDelay = 2f;

    // 맞은 뒤 무적 동안 빨강 켜짐 · 꺼짐이 바뀌는 간격 (초)
    private const float HurtBlinkInterval = 0.1f;

    [SerializeField] private PlayerConfig playerConfig;

    [Header("피격 깜빡임")]
    [SerializeField] private GameObject model;                                  // 깜빡일 캐릭터 모델 (Body/Model)
    [SerializeField] private Color hurtBlinkColor = new Color(1f, 0.2f, 0.2f);  // 모델 기본색에 곱하는 색

    private PlayerController playerController;
    private Renderer[] modelRenderers;           // 모델의 몸 · 머리카락 · 안경 등
    private MaterialPropertyBlock blinkBlock;    // 빨강을 넣은 블록. 재질 사본을 만들지 않으려고 씀
    private bool isBlinkOn;

    private float hurtElapsedTime;   // 마지막으로 맞은 뒤 지난 시간
    private float deadElapsedTime;   // 쓰러진 뒤 지난 시간

    public float Health { get; private set; }

    public bool IsDead => Health <= 0f;

    // 체력이 바뀔 때마다 알림. 체력 표시 UI가 받아서 다시 그린다
    public event Action OnHealthChanged;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        Health = playerConfig.maxHealth;

        // 처음에는 무적이 아니게 무적 시간이 다 지난 것으로 시작
        hurtElapsedTime = playerConfig.hurtInvincibleTime;

        // 켜진 렌더러만 모음 (모델 안의 꺼진 다른 캐릭터는 뺌)
        modelRenderers = model.GetComponentsInChildren<Renderer>();
        blinkBlock = new MaterialPropertyBlock();
        blinkBlock.SetColor("_BaseColor", hurtBlinkColor);
    }

    private void Update()
    {
        hurtElapsedTime += Time.deltaTime;

        // 1. 맞은 뒤 무적 동안 몸을 빨갛게 깜빡인다 (0.1초 켜짐 → 0.1초 꺼짐 반복)
        bool shouldBlinkOn = false;
        if (hurtElapsedTime < playerConfig.hurtInvincibleTime)
        {
            int blinkIndex = (int)(hurtElapsedTime / HurtBlinkInterval);
            shouldBlinkOn = blinkIndex % 2 == 0;
        }

        // 켜짐 · 꺼짐이 바뀔 때만 렌더러에 넣는다. null이면 원래 색
        if (shouldBlinkOn != isBlinkOn)
        {
            isBlinkOn = shouldBlinkOn;
            foreach (Renderer modelRenderer in modelRenderers)
            {
                if (isBlinkOn)
                    modelRenderer.SetPropertyBlock(blinkBlock);
                else
                    modelRenderer.SetPropertyBlock(null);
            }
        }

        // 2. 쓰러졌으면 잠시 뒤 씬을 처음부터 다시 연다
        if (IsDead)
        {
            deadElapsedTime += Time.deltaTime;
            if (deadElapsedTime >= RestartDelay)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // 적 공격에 맞았을 때. 무적이면(맞은 직후 · 대시 시작 직후) 무시한다
    public void TakeDamage(float damage)
    {
        if (IsDead)
            return;

        bool isInvincible = hurtElapsedTime < playerConfig.hurtInvincibleTime || playerController.IsDashInvincible;
        if (isInvincible)
            return;

        Health = Mathf.Max(0f, Health - damage);
        hurtElapsedTime = 0f;
        OnHealthChanged?.Invoke();

        // 쓰러지면 조작을 끈다 (이동 · 대시 · 스윙 모두 PlayerController가 돌린다)
        if (IsDead)
            playerController.enabled = false;
    }
}
