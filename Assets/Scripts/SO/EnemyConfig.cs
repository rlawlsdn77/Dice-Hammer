using UnityEngine;

// 적 종류별 기본 수치. 종류마다 에셋 1개 (EnemyConfig_ChipGuard 등).
// 여러 적이 같이 쓰는 에셋이라 적마다 바뀌는 값(지금 체력 등)은 넣지 않는다. 지금 코드가 쓰는 값만 둔다.
[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Scriptable Objects/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    public float speed;         // 이동 속도 (m/s)
    public float attackRange;   // 이 거리(중심 사이) 안이면 멈춰서 공격 (m)
}
