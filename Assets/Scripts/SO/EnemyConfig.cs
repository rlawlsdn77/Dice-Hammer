using UnityEngine;

// 적 기본 수치 (기획서 4-3, 5). 적 종류마다 에셋 1개 (EnemyConfig_ChipGuard 등).
// 여러 적이 같은 에셋을 같이 쓰므로, 적마다 바뀌는 값(지금 체력 등)은 여기 두지 않고 Enemy가 가진다.
// 예고 시간 · 공격 간격 · 칩 · 점수 · 엘리트 배율은 그 기능을 만들 때 추가.
[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Scriptable Objects/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [Header("스탯")]
    public int maxHp;
    public float attack;        // 공격 피해

    [Header("이동")]
    public float speed;         // m/s
    public float attackRange;   // 이 거리(중심 사이) 안이면 멈춰서 공격 (m)
}
