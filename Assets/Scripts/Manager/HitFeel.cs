using UnityEngine;

// 타격감 단계 (HitFeelConfig의 히트스톱 시간 하나씩)
public enum HitFeelLevel { Normal, PairBreak, Jackpot, Hurt }

// 히트스톱: 때리거나 맞은 순간 게임을 아주 잠깐 멈춰서 손맛을 낸다.
// 여기서는 멈출 시간만 정하고, 실제로 시간을 멈추는 것(Time.timeScale)은 RunManager가 일시정지와 함께 정한다.
// 멈춘 동안에도 Update는 불리므로 실제 시간(unscaledDeltaTime)으로 센다.
public class HitFeel : MonoBehaviour
{
    [SerializeField] private HitFeelConfig config;
    [SerializeField] private RunManager runManager;   // 일시정지 중인지

    private float hitStopRemainTime;   // 0보다 크면 히트스톱 중 (실제 시간 초)

    // 히트스톱 중인지. RunManager가 보고 시간을 멈춘다
    public bool IsStopping => hitStopRemainTime > 0f;

    private void Update()
    {
        if (hitStopRemainTime > 0f)
            hitStopRemainTime -= Time.unscaledDeltaTime;
    }

    // level 단계만큼 멈춰 달라고 한다. 이미 멈춘 중이면 남은 시간과 새 시간 중 긴 쪽으로 (겹치면 가장 큰 것 하나만).
    // 일시정지 중에는 받지 않는다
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
    }
}
