using UnityEngine;

// 플레이어 이동 · 카메라 · 십자 수치.
// 지금 코드가 쓰는 값만 둔다.
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [Header("이동")]
    public float moveSpeed = 6f;               // m/s
    public float swingMoveSpeedRate = 0.3f;    // 스윙 중 이동 배율
    public float moveAcceleration = 60f;       // m/s², 0.1초에 최고 속도
    public float moveDeceleration = 80f;       // m/s², 약 0.075초에 멈춤
    public float turnSpeed = 1080f;            // 모델이 바라보는 방향으로 도는 속도 (°/s)

    [Header("대시")] 
    public float dashSpeed = 10f;              // 대시 속도
    public float dashCoolTime = 1f;            // 대시 쿨타임
    public float dashDuration = 0.3f;          // 대시하는 시간

    [Header("카메라 (옆으로 돌리지 않음: 화면 오른쪽 = +X, 화면 위 = +Z)")]
    public float cameraPitch = 50f;            // 내려다보는 각
    public float viewHeight = 15f;             // 화면 세로 (m)

    [Header("발밑 십자")]
    public float crossCellSize = 0.8f;         // 칸 하나 (m)
}
