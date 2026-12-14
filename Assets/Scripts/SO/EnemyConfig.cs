using UnityEngine;

// 적 종류별 기본 수치. 종류마다 에셋 1개 (EnemyConfig_ChipGuard 등).
// 여러 적이 같이 쓰는 에셋이라 적마다 바뀌는 값(지금 체력 등)은 넣지 않는다.
// 종류만의 수치(가드 · 돌진 · 머리 숫자)는 아래 칸에 두고 그 종류만 채운다 (FaceData와 같은 방식).
[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Scriptable Objects/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    public EnemyType type;
    public int poolCount = 30;   // 미리 만들어 둘 수 = 이 종류가 동시에 나올 수 있는 최대 수
    public int chipReward;       // 처치하면 들어오는 칩 (기획서 4-6)

    public float maxHp;         // 최대 체력
    public float speed;         // 이동 속도 (m/s)
    public float attackRange;   // 이 거리(중심 사이) 안이면 멈춰서 공격 (m)

    [Header("공격 (예고 → 내려치기 → 간격)")]
    public float attack;                 // 공격 피해
    public float attackTelegraphTime;    // 예고 시간 (초). 바닥 원을 보여 주고 이 시간 뒤에 내려친다
    public float attackInterval;         // 내려친 뒤 다음 예고까지 (초)
    public float attackRadius;           // 맞는 범위 = 앞 attackRange 지점을 가운데로 한 원의 반지름 (m)

    [Header("맞았을 때")]
    public float knockbackTime = 0.25f;  // 넉백으로 밀려나는 시간 (초). 이 시간 동안 같은 속도로 밀려남
    public float dyingTime = 0.2f;       // 쓰러져 작아지며 사라지는 시간 (초). 그동안 판정에 안 걸리고 길도 막지 않음

    [Header("몸 돌리기")]
    public float turnSpeed;   // 대상 쪽으로 몸을 돌리는 속도 (°/초). 0이면 바로 돎 (칩 경비원)

    [Header("카드 방패병만")]
    public float guardAngle;             // 정면 가드 각도 (°). 플레이어가 정면 이 각도 안에 있으면 가드
    public float guardDamageReduction;   // 가드 중 받는 피해 감소 (0.9 = −90%, 파생 피해 포함). 가드 중에는 넉백도 안 받음
    public int guardBreakPip;            // 이 면으로 직접 치면 가드가 깨짐 (5 강타). 깨는 타격의 피해 · 넉백은 온전히 들어감
    public float guardBreakTime;         // 가드가 깨져 있는 시간 (초)
    public float pushDistance;           // 공격이 닿으면 플레이어를 미는 거리 (m)

    [Header("룰렛 굴리개만")]
    public float keepDistanceMin;    // 이보다 가까우면 물러남 (m)
    public float keepDistanceMax;    // 이보다 멀면 다가감 (m). 그 사이에서 간격마다 돌진 예고
    public float chargeDistance;     // 돌진 거리 (m). 예고 선 길이와 같음 (폭 = attackRadius × 2)
    public float chargeSpeed;        // 돌진 속도 (m/s)
    public float wheelRadius;        // 룰렛 휠 반지름 (m). 돌진 중 굴러가는 각도 계산
    public float shieldStunTime;     // 돌진을 보호막이 막으면 기절 (초)
    public float wallStunTime;       // 돌진하다 레일에 부딪히면 기절 (초)
    public float stunDamageBonus;    // 기절 동안 받는 피해 증가 (0.5 = +50%)

    [Header("주사위 머리 경호원만")]
    public float headChangeTime;   // 머리 숫자가 바뀌는 간격 (초)
    public float headBlinkTime;    // 바뀌기 전 깜빡이는 시간 (초)
}
