using UnityEngine;

// 적 종류별 기본 수치. 종류마다 에셋 1개 (EnemyConfig_ChipGuard 등).
// 여러 적이 같이 쓰는 에셋이라 적마다 바뀌는 값(지금 체력 등)은 넣지 않는다.
// 종류만의 수치(가드 · 돌진 · 머리 숫자)는 아래 칸에 두고 그 종류만 채운다 (FaceData와 같은 방식).
[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Scriptable Objects/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    public EnemyType type;
    public int poolCount = 30;   // 미리 만들어 둘 수 = 이 종류가 동시에 나올 수 있는 최대 수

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
}
