using System;
using UnityEngine;

// 적 공격이 어떻게 되었는지. 굴리개 · 보스 돌진은 보호막에 막히면 기절한다
public enum HurtResult
{
    Ignored,   // 쓰러졌거나 무적 (피격 · 대시 · 보호막 깨진 직후 · 테스트)
    Blocked,   // 보호막이 막음 (보호막이 깨짐)
    Hurt,      // 체력이 깎임
}

// 플레이어 체력 · 보호막 · 피격 · 쓰러짐.
// 맞은 직후와 대시 시작 직후에는 무적이고(맞은 뒤 무적 동안 몸이 빨갛게 깜빡임),
// 체력이 0이 되면 조작을 끈다 (결과 표시 · 다시 시작은 RunManager). 깜빡임 색 · 간격은 FeedbackConfig.
public class PlayerHealth : MonoBehaviour, IBakeable
{
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private FeedbackConfig feedbackConfig;

    [Header("피격 깜빡임")]
    [SerializeField] private GameObject model;                  // 깜빡일 캐릭터 모델 (Body/Model)
    [SerializeField] private Renderer[] modelRenderers;         // 모델의 켜진 렌더러 (편집 중에 채움, 모델 안의 꺼진 다른 캐릭터는 뺌)

    [Header("보호막")]
    [SerializeField] private GameObject barrierRing;   // 보호막이 있는 동안 발밑에 켜는 파란 원 (자식 BarrierRing, 평소 꺼짐)

    [SerializeField] private HitFeel hitFeel;   // 맞은 순간 히트스톱 (Manager/HitFeel)

    private PlayerController playerController;
    private MaterialPropertyBlock blinkBlock;    // 빨강을 넣은 블록. 재질 사본을 만들지 않으려고 씀
    private bool isBlinkOn;

    private float hurtElapsedTime;           // 마지막으로 맞은 뒤 지난 시간
    private float barrierRemainTime;         // 보호막(1겹) 남은 시간. 0보다 크면 다음 피격 1번을 막는다 (4 방패)
    private float barrierBreakElapsedTime;   // 보호막이 깨진 뒤 지난 시간 (깨진 직후 잠깐 무적)

    public float Health { get; private set; }

    public bool IsDead => Health <= 0f;

    public bool HasBarrier => barrierRemainTime > 0f;

    // 체력이나 보호막이 바뀔 때마다 알림. 체력 표시 UI가 받아서 다시 그린다
    public event Action OnHealthChanged;

    // 체력이 깎일 때마다 깎인 양을 알림 (보호막 · 무적으로 막은 공격은 빼고). 플레이 기록(PlayLog)이 받는다
    public event Action<float> OnHurt;

    // 테스트용 무적 (개발 키 F2). 켜 두면 적 공격을 전부 무시한다
    public bool IsInvincibleForTest { get; set; }

    // 편집 중: 깜빡일 렌더러를 모아 둔다 (켜진 렌더러만)
    public void Bake()
    {
#if UNITY_EDITOR
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        if (modelRenderers != null && System.Linq.Enumerable.SequenceEqual(modelRenderers, renderers))
            return;

        BakeUtility.Record(this);
        modelRenderers = renderers;
        BakeUtility.Done(this);
#endif
    }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        Health = playerConfig.maxHealth;

        // 처음에는 무적이 아니게 무적 시간이 다 지난 것으로 시작
        hurtElapsedTime = playerConfig.hurtInvincibleTime;
        barrierBreakElapsedTime = playerConfig.barrierBreakInvincibleTime;

        blinkBlock = new MaterialPropertyBlock();
        blinkBlock.SetColor("_BaseColor", feedbackConfig.hurtBlinkColor);
    }

    private void Update()
    {
        hurtElapsedTime += Time.deltaTime;
        barrierBreakElapsedTime += Time.deltaTime;

        // 1. 맞은 뒤 무적 동안 몸을 빨갛게 깜빡인다 (0.1초 켜짐 → 0.1초 꺼짐 반복)
        bool shouldBlinkOn = false;
        if (hurtElapsedTime < playerConfig.hurtInvincibleTime)
        {
            int blinkIndex = (int)(hurtElapsedTime / feedbackConfig.hurtBlinkInterval);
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

        // 2. 보호막 시간이 다 되면 없앤다
        if (HasBarrier)
        {
            barrierRemainTime -= Time.deltaTime;
            if (HasBarrier == false)
                OnHealthChanged?.Invoke();
        }

        // 3. 보호막이 있는 동안만 발밑 원을 켠다 (얻음 · 깨짐 · 시간 끝 모두 여기서)
        barrierRing.SetActive(HasBarrier);
    }

    // 체력을 amount만큼 채운다 (최대 체력까지). 웨이브를 클리어하면 RunManager가 부른다
    public void Heal(float amount)
    {
        if (IsDead)
            return;

        Health = Mathf.Min(playerConfig.maxHealth, Health + amount);
        OnHealthChanged?.Invoke();
    }

    // 4 방패: 보호막 1겹을 duration초 동안 얻는다. 이미 있으면 새 것으로 덮어씀 (쌓이지 않음)
    public void GiveBarrier(float duration)
    {
        if (IsDead)
            return;

        barrierRemainTime = duration;
        OnHealthChanged?.Invoke();
    }

    // 적 공격에 맞았을 때. 무적이면(맞은 직후 · 보호막이 깨진 직후 · 대시 시작 직후) 무시하고, 보호막이 있으면 보호막만 깨진다
    public HurtResult TakeDamage(float damage)
    {
        if (IsDead || IsInvincibleForTest)
            return HurtResult.Ignored;

        bool isHurtInvincible = hurtElapsedTime < playerConfig.hurtInvincibleTime;
        bool isBarrierBreakInvincible = barrierBreakElapsedTime < playerConfig.barrierBreakInvincibleTime;
        if (isHurtInvincible || isBarrierBreakInvincible || playerController.IsDashInvincible)
            return HurtResult.Ignored;

        // 보호막이 막으면 깨지고, 적 둘이 거의 같이 쳐도 한꺼번에 맞지 않게 잠깐 무적
        if (HasBarrier)
        {
            barrierRemainTime = 0f;
            barrierBreakElapsedTime = 0f;
            OnHealthChanged?.Invoke();
            return HurtResult.Blocked;
        }

        float hurtAmount = Mathf.Min(Health, damage);
        Health = Health - hurtAmount;
        hurtElapsedTime = 0f;
        OnHealthChanged?.Invoke();
        OnHurt?.Invoke(hurtAmount);
        hitFeel.HitStop(HitFeelLevel.Hurt);

        // 쓰러지면 조작을 끈다 (이동 · 대시 · 스윙 모두 PlayerController가 돌린다)
        if (IsDead)
            playerController.enabled = false;
        return HurtResult.Hurt;
    }
}
