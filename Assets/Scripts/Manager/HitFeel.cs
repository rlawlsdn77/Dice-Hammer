using UnityEngine;

// 타격감 단계 (HitFeelConfig의 히트스톱 시간 하나씩)
public enum HitFeelLevel { Normal, PairBreak, Jackpot, Hurt }

// 히트스톱: 때리거나 맞은 순간 게임을 아주 잠깐 멈춰서 손맛을 낸다 (Time.timeScale = 0).
// 멈춘 동안에도 Update는 불리므로 실제 시간(unscaledDeltaTime)으로 세고, 끝나면 시간을 다시 흐르게 한다.
// 일시정지(RunManager)도 Time.timeScale을 쓰므로, 일시정지 중에는 멈추지도 되돌리지도 않는다.
public class HitFeel : MonoBehaviour
{
    [SerializeField] private HitFeelConfig config;
    [SerializeField] private RunManager runManager;   // 일시정지 중인지

    private float hitStopRemainTime;   // 0보다 크면 히트스톱 중 (실제 시간 초)

    private void Update()
    {
        if (hitStopRemainTime <= 0f)
            return;

        hitStopRemainTime -= Time.unscaledDeltaTime;
        if (hitStopRemainTime <= 0f && runManager.IsPaused == false)
            Time.timeScale = 1f;
    }

    // level 단계만큼 멈춘다. 이미 멈춘 중이면 남은 시간과 새 시간 중 긴 쪽으로 (겹치면 가장 큰 것 하나만)
    public void HitStop(HitFeelLevel level)
    {
        if (runManager.IsPaused)
            return;

        float time = config.normalHitStop;
        if (level == HitFeelLevel.PairBreak)
            time = config.pairHitStop;
        else if (level == HitFeelLevel.Jackpot)
            time = config.jackpotHitStop;
        else if (level == HitFeelLevel.Hurt)
            time = config.hurtHitStop;

        hitStopRemainTime = Mathf.Max(hitStopRemainTime, time);
        Time.timeScale = 0f;
    }
}
