using UnityEngine;

// 주사위 면 하나의 수치. 면마다 에셋 1개 (FaceData_1_Mark 등 6개).
// 지금 코드가 쓰는 값만 둔다. 효과 수치는 면 효과를 만들 때 추가.
[CreateAssetMenu(fileName = "FaceData", menuName = "Scriptable Objects/FaceData")]
public class FaceData : ScriptableObject
{
    public int pip;          // 면 숫자 (1~6)
    public float damage;     // 해머로 친 적에게 주는 피해
}
