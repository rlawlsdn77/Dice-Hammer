using UnityEngine;

// 관중 환호 게이지와 피버 타임. 적 처치(Enemy) · 조합 · 잭팟(PlayerSwing)으로 차고, 가득 차면 피버 타임이 저절로 시작된다.
// 피버 중에는 스윙 쿨다운이 짧아지고 해머 직접 피해가 커진다 (PlayerSwing이 IsFever를 봄).
// 피버 중에는 게이지가 차지 않고, 바는 남은 피버 시간만큼 줄어든다. 표시: 체력 패널 위 금색 바(UI_Health) · FEVER 배너 · 발밑 금색 원.
public class CheerGauge : MonoBehaviour
{
    [SerializeField] private CheerConfig cheerConfig;
    [SerializeField] private GameObject feverRing;   // 피버 중에 켜는 발밑 금색 원 (Player/FeverRing, 평소 꺼짐)
    [SerializeField] private UI_Banner banner;       // "FEVER!" 글자

    private float cheer;              // 지금 찬 양 (0 ~ maxCheer)
    private float feverRemainTime;    // 0보다 크면 피버 중

    public bool IsFever => feverRemainTime > 0f;

    // 피버 타임이 시작될 때마다 알림. 플레이 기록(PlayLog)이 받는다
    public event System.Action OnFeverStarted;

    // 바 길이 (0~1): 평소에는 찬 비율, 피버 중에는 남은 피버 시간 비율
    public float GaugeRatio
    {
        get
        {
            if (IsFever)
                return feverRemainTime / cheerConfig.feverDuration;
            return cheer / cheerConfig.maxCheer;
        }
    }

    private void Start()
    {
        feverRing.SetActive(false);
    }

    private void Update()
    {
        // 가득 차면 피버 시작. 더할 때 바로 시작하지 않고 여기서 해서, 같은 타격의 조합 배너가 먼저 뜨고 FEVER 배너가 뒤따른다
        if (IsFever == false && cheer >= cheerConfig.maxCheer)
            StartFever();

        if (IsFever)
        {
            feverRemainTime -= Time.deltaTime;
            if (feverRemainTime <= 0f)
                feverRing.SetActive(false);
        }
    }

    // 적을 쓰러뜨렸을 때 (Enemy가 쓰러지기 시작할 때 부름)
    public void AddKill()
    {
        AddCheer(cheerConfig.killCheer);
    }

    // 조합이 터졌을 때 (잭팟이면 잭팟 몫도 더함)
    public void AddPairBreak(bool isJackpot)
    {
        AddCheer(cheerConfig.pairCheer);
        if (isJackpot)
            AddCheer(cheerConfig.jackpotCheer);
    }

    private void AddCheer(float amount)
    {
        // 피버 중에는 차지 않는다
        if (IsFever)
            return;

        cheer = Mathf.Min(cheer + amount, cheerConfig.maxCheer);
    }

    private void StartFever()
    {
        cheer = 0f;
        feverRemainTime = cheerConfig.feverDuration;
        feverRing.SetActive(true);
        banner.ShowFever();
        OnFeverStarted?.Invoke();
    }

    // 테스트용 (개발 키 F3): 게이지를 가득 채운다. 다음 Update에 피버가 시작된다
    public void FillForTest()
    {
        AddCheer(cheerConfig.maxCheer);
    }
}
