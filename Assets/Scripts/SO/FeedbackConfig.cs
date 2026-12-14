using UnityEngine;

// 화면 표시 수치 (색 · 시간 · 높이 · 미리 만들어 둘 개수). 게임 규칙에는 영향이 없고 보이는 것만 바꾼다.
// 몸 색은 Synty 셰이더 기본색에 곱하는 값이라 1보다 크면 밝아진다.
[CreateAssetMenu(fileName = "FeedbackConfig", menuName = "Scriptable Objects/FeedbackConfig")]
public class FeedbackConfig : ScriptableObject
{
    [Header("적 몸 색")]
    public float hitFlashTime = 0.1f;                                   // 맞은 직후 하얗게 번쩍이는 시간 (초)
    [ColorUsage(false, true)] public Color hitFlashColor = new Color(3f, 3f, 3f);
    [ColorUsage(false, true)] public Color knockbackColor = new Color(4f, 1.5f, 3f);         // 밀려나는 동안 (분홍. 옷이 짙은 초록이라 초록도 1보다 커야 어두워지지 않음)
    [ColorUsage(false, true)] public Color telegraphBlinkColor = new Color(4f, 0.6f, 0.6f);   // 공격 예고 중 깜빡이는 빨강 (맞은 하양 · 넉백 분홍과 다르게)
    [ColorUsage(false, true)] public Color stunColor = new Color(2.5f, 2.5f, 0.6f);          // 기절 중 (노랑)
    public float telegraphBlinkInterval = 0.1f;                         // 예고 깜빡임 켜짐 · 꺼짐 간격 (초)
    public Color markedBarColor = Color.white;                          // 1 표식이 붙은 적의 머리 위 체력 막대

    [Header("플레이어 몸 색")]
    public Color hurtBlinkColor = new Color(1f, 0.2f, 0.2f);            // 맞은 뒤 무적 동안 깜빡이는 색
    public float hurtBlinkInterval = 0.1f;                              // 깜빡임 켜짐 · 꺼짐 간격 (초)

    [Header("바닥 표시 높이 (발 기준 m, 높을수록 위에 보임. 십자는 0.04)")]
    public float aimFanHeight = 0.02f;         // 공격 범위 부채꼴
    public float effectCircleHeight = 0.03f;   // 6 폭발 · 조합 효과 범위 원
    public float telegraphHeight = 0.05f;      // 적 공격 예고 원 · 스폰 예고 원

    [Header("공격 범위 부채꼴")]
    public Color aimNormalColor = new Color(1f, 0.85f, 0.2f, 1f);       // 평소 노랑
    public Color aimEnemyInFanColor = new Color(1f, 0.55f, 0.1f, 1f);   // 범위 안에 적이 있으면 진한 금색
    public float aimCooldownAlpha = 0.3f;                               // 스윙 쿨다운 중 진하기 (1 = 그대로)

    [Header("면 · 조합 효과 표시 (초)")]
    public float blastFlashTime = 0.2f;        // 6 폭발 범위 원
    public float lightningShowTime = 0.25f;    // 3 번개 선
    public int lightningPointCount = 8;        // 번개 선을 꺾는 점 수 (양 끝 포함)
    public float lightningJitter = 0.3f;       // 꺾인 점을 옆으로 흔드는 폭 (m)
    public float effectCircleTime = 0.25f;     // 조합 효과 범위 원

    [Header("금색 칸 깜빡임 (cycle초마다 앞 onTime초만 보임)")]
    public float goldBlinkCycle = 0.5f;
    public float goldBlinkOnTime = 0.35f;

    [Header("피해 숫자 (적 머리 위, 화면 HUD 아래층)")]
    public float damageNumberTime = 0.6f;          // 떠 있는 시간 (초). 뒤쪽 절반 동안 흐려짐
    public float damageNumberStartHeight = 1.4f;   // 적 가운데(피벗)에서 이만큼 위에서 시작 (m). 머리 위 체력바(1.1m)보다 조금 위
    public float damageNumberRise = 0.8f;          // 떠 있는 동안 올라가는 높이 (m)
    public float damageNumberSpread = 0.3f;        // 한 적이 여러 번 맞아도 덜 겹치게 옆으로 흩는 폭 (m)
    public Color directDamageColor = Color.white;                    // 해머 직접 피해 (면 피해 · 2 연타)
    public Color derivedDamageColor = new Color(1f, 0.85f, 0.3f);    // 파생 피해 (3 번개 · 조합 효과 · 벽꽝)
    public Color chipNumberColor = new Color(0.55f, 1f, 0.6f);      // 처치 칩 "+N"
    public float chipNumberHeight = 0.5f;          // 칩 글자는 피해 숫자보다 이만큼 위에서 시작 (m)
    public float markedDamageScale = 1.3f;         // 1 표식으로 커진 피해는 글자를 이만큼 크게

    [Header("HUD 색")]
    public Color cheerColor = new Color(0.85f, 0.65f, 0.15f);           // 환호 게이지 차는 중 (금색)
    public Color feverBarColor = new Color(1f, 0.9f, 0.35f);            // 피버 중 게이지 (밝은 금색)
    public Color dashReadyColor = new Color(0.35f, 0.85f, 1f);          // 대시할 수 있음
    public Color dashChargingColor = new Color(0.4f, 0.45f, 0.55f);     // 대시 쿨다운 중
    public Color jackpotBannerColor = new Color(1f, 0.8f, 0.1f);
    public Color feverBannerColor = new Color(1f, 0.6f, 0.15f);

    [Header("HUD 시간 (초)")]
    public float bannerTime = 1f;              // 가운데 아래 배너 (조합 · 잭팟 · 피버)
    public float waveClearBannerTime = 2.5f;   // "웨이브 N 클리어!"를 보여 준 뒤 각인소를 연다
    public float restartInputDelay = 1f;       // 판이 끝난 뒤 이만큼 지나야 Enter로 다시 시작 (싸우던 손으로 바로 넘기지 않게)

    [Header("미리 만들어 둘 개수 (편집 중에 씬에 만들어 둠)")]
    public int effectCircleCount = 16;         // 조합 효과 범위 원 (연쇄 폭발은 맞은 적마다 하나)
    public int damageNumberCount = 40;         // 피해 숫자 (한 번에 떠 있을 수 있는 최대 수)
}
