using UnityEngine;

// 쿼터뷰 카메라 (기획서 3-2). 정사영, 내려다보는 각 50° · 방위 45°, 회전하지 않음.
// 데드존: 플레이어가 화면 가운데 상자(데드존) 안에서 움직일 때는 카메라가 가만히 있고,
//         상자 밖으로 나가려 할 때만 나간 만큼 따라간다.
// 데드존은 씬 뷰에 초록 상자로 보인다 (Game 뷰에서도 Gizmos 버튼을 켜면 보임).
// 아직 없는 것: 설정 '가깝게' · '넓게', 화면 흔들림(HitFeel).
public class CameraFollow : MonoBehaviour
{
    public PlayerConfig playerConfig;   // 각도 · 화면 세로는 여기서 읽음
    public Transform target;            // 따라갈 대상 (Player)

    [Header("데드존 (바닥 기준 m)")]
    [SerializeField] private float deadZoneWidth = 8f;     // 화면 가로 방향 폭
    [SerializeField] private float deadZoneDepth = 4.5f;   // 화면 세로 방향(바닥 앞뒤) 길이

    // 대상에서 카메라까지 거리. 정사영이라 화면 크기와는 상관없고, 벽 · 적이 잘리지 않을 만큼만 멀면 된다
    [SerializeField] private float distance = 30f;

    // 카메라가 바라보는 점 (화면 가운데). 데드존 상자의 가운데이기도 함
    private Vector3 focusPoint;

    private void Start()
    {
        // 정사영 크기 = 화면 세로의 절반.
        // 정사영이라 카메라를 멀리 둬도 보이는 범위는 안 바뀌고, 이 크기로만 정해진다.
        Camera cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = playerConfig.viewHeight * 0.5f;

        // 카메라는 회전하지 않으므로 처음에 한 번만 정한다
        transform.rotation = Quaternion.Euler(playerConfig.cameraPitch, playerConfig.cameraYaw, 0f);

        // 처음에는 플레이어를 화면 가운데에 둔다
        focusPoint = target.position;
    }

    // 플레이어가 Update에서 움직인 뒤에 따라가야 떨리지 않는다
    private void LateUpdate()
    {
        // 1. 플레이어가 데드존 가운데에서 얼마나 떨어져 있는지 (화면 기준: x = 오른쪽, y = 위, 단위 m)
        Vector2 offset = playerConfig.WorldToScreen(target.position - focusPoint);

        // 2. 상자 밖으로 나간 만큼만 카메라를 옮긴다 (상자 안이면 0)
        float halfWidth = deadZoneWidth * 0.5f;
        float halfDepth = deadZoneDepth * 0.5f;
        Vector2 move = Vector2.zero;

        if (offset.x > halfWidth) move.x = offset.x - halfWidth;
        else if (offset.x < -halfWidth) move.x = offset.x + halfWidth;

        if (offset.y > halfDepth) move.y = offset.y - halfDepth;
        else if (offset.y < -halfDepth) move.y = offset.y + halfDepth;

        focusPoint = focusPoint + playerConfig.ScreenToWorld(move);
        focusPoint.y = target.position.y;   // 높이는 플레이어를 그대로 따라간다

        // 3. 카메라 자리 = 바라보는 점에서 카메라가 보는 방향의 반대로 distance만큼 물러난 곳
        transform.position = focusPoint - transform.forward * distance;
    }

    // 에디터에서 데드존 상자를 보여 준다 (빌드에는 안 들어감)
    private void OnDrawGizmos()
    {
        if (playerConfig == null || target == null)
            return;

        // 플레이 중에는 지금 데드존 위치, 편집 중에는 플레이어 위치에 그린다
        Vector3 center = target.position;
        if (Application.isPlaying)
            center = focusPoint;

        // 바닥(플레이어 발 높이)에 그린다. 플레이어 피벗이 몸 가운데라서 CharacterController로 발 높이를 구함
        CharacterController body = target.GetComponent<CharacterController>();
        if (body != null)
            center.y = body.bounds.min.y + 0.05f;

        // 상자의 네 모서리 (화면 기준으로 왼쪽 아래 → 오른쪽 아래 → 오른쪽 위 → 왼쪽 위)
        float halfWidth = deadZoneWidth * 0.5f;
        float halfDepth = deadZoneDepth * 0.5f;
        Vector3 corner1 = center + playerConfig.ScreenToWorld(new Vector2(-halfWidth, -halfDepth));
        Vector3 corner2 = center + playerConfig.ScreenToWorld(new Vector2(halfWidth, -halfDepth));
        Vector3 corner3 = center + playerConfig.ScreenToWorld(new Vector2(halfWidth, halfDepth));
        Vector3 corner4 = center + playerConfig.ScreenToWorld(new Vector2(-halfWidth, halfDepth));

        Gizmos.color = Color.green;
        Gizmos.DrawLine(corner1, corner2);
        Gizmos.DrawLine(corner2, corner3);
        Gizmos.DrawLine(corner3, corner4);
        Gizmos.DrawLine(corner4, corner1);
    }
}
