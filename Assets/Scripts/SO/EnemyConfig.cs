using UnityEngine;

// 적 기본 수치. 여러 적이 같은 에셋을 같이 쓰므로, 적마다 바뀌는 값(지금 체력 등)은 여기 두지 않고 Enemy가 가진다.
[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Scriptable Objects/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [Header("스탯")]
    public int maxHp;
    public float attack;

    [Header("이동")]
    public float speed;   // m/s
}
