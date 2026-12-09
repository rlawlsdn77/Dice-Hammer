using UnityEngine;

// 플레이어 기본 수치 (기획서 4-1, 5 PlayerConfig).
// 지금 코드가 쓰는 값만 둔다. 체력 · 대시 · 설정 화면(가깝게 · 넓게 · 십자 작게) 값은
// 그 기능을 만들 때 기획서 4-1 · 5절 값으로 추가한다.
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [Header("이동")]
    public float moveSpeed = 6f;               // m/s
    public float swingMoveSpeedRate = 0.3f;    // 스윙 중 이동 배율
    public float moveAcceleration = 60f;       // m/s², 0.1초에 최고 속도
    public float moveDeceleration = 80f;       // m/s², 약 0.075초에 멈춤
    public float turnSpeed = 1080f;            // 모델이 바라보는 방향으로 도는 속도 (°/s)

    [Header("카메라")]
    public float cameraPitch = 50f;            // 내려다보는 각
    public float cameraYaw = 45f;              // 방위
    public float viewHeight = 15f;             // 화면 세로 (m)

    [Header("발밑 십자")]
    public float crossCellSize = 0.8f;         // 칸 하나 (m)

    // 카메라 방위만큼 Y축으로 돌리는 회전. 발밑 십자를 화면에 맞춰 돌릴 때 쓴다
    public Quaternion GetScreenRotation()
    {
        return Quaternion.Euler(0f, cameraYaw, 0f);
    }

    // 화면 방향 → 월드 바닥 방향.
    // 화면 방향은 x = 화면 오른쪽, y = 화면 위쪽 (WASD 입력과 같음). 예: (0, 1) → 화면 위쪽으로 가는 바닥 방향
    // 카메라가 45° 돌아 있으므로, 화면 위쪽은 월드에서 +Z가 아니라 +X와 +Z 사이다.
    public Vector3 ScreenToWorld(Vector2 screenDir)
    {
        Vector3 flatDir = new Vector3(screenDir.x, 0f, screenDir.y);
        return GetScreenRotation() * flatDir;
    }

    // 월드 방향 → 화면 방향 (ScreenToWorld의 반대). 높이(y)는 버린다
    public Vector2 WorldToScreen(Vector3 worldDir)
    {
        Vector3 flatDir = Quaternion.Inverse(GetScreenRotation()) * worldDir;
        return new Vector2(flatDir.x, flatDir.z);
    }
}
