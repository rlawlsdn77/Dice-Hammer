using UnityEngine;

// 정사영 카메라(+Z 쪽을 50° 내려다봄). 플레이어가 데드존 상자 밖으로 나간 만큼만 따라간다.
// 카메라는 회전하지 않아서 화면 오른쪽 = +X, 화면 위 = +Z. 데드존은 씬 뷰에 초록 상자로 보인다.
// 각도 · 화면 세로 · 데드존은 PlayerConfig. 정사영 크기 · 각도는 편집 중에 카메라에 미리 넣어 둔다 (Bake).
public class CameraFollow : MonoBehaviour, IBakeable
{
    [SerializeField] private PlayerConfig playerConfig;   // 내려다보는 각 · 화면 세로 · 데드존 · 거리
    [SerializeField] private Transform target;            // 따라갈 대상 (Player)

    private Camera cam;

    // 카메라가 바라보는 점 (화면 가운데). 데드존 상자의 가운데이기도 함
    private Vector3 focusPoint;

    // 편집 중: 정사영 크기 = 화면 세로의 절반, 각도 = 내려다보는 각 (카메라는 회전하지 않음)
    public void Bake()
    {
#if UNITY_EDITOR
        BakeUtility.SetOrthographicSize(GetComponent<Camera>(), playerConfig.viewHeight * 0.5f);
        BakeUtility.SetRotation(transform, Quaternion.Euler(playerConfig.cameraPitch, 0f, 0f));
#endif
    }

    // 화면 세로(m)를 바꾼다 (일시정지 화면 테스트 설정, PlaytestTools가 부름). 기본값은 편집 중에 넣어 둔 PlayerConfig.viewHeight
    public void SetViewHeight(float viewHeight)
    {
        cam.orthographicSize = viewHeight * 0.5f;
    }

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Start()
    {
        // 처음에는 플레이어를 화면 가운데에 둔다
        focusPoint = target.position;
    }

    // 플레이어가 Update에서 움직인 뒤에 따라가야 떨리지 않는다
    private void LateUpdate()
    {
        // 1. 플레이어가 데드존 가운데에서 얼마나 떨어져 있는지 (x = 화면 오른쪽, z = 화면 위, 단위 m)
        Vector3 offset = target.position - focusPoint;

        // 2. 상자 밖으로 나간 만큼만 카메라를 옮긴다 (상자 안이면 0)
        float halfWidth = playerConfig.deadZoneWidth * 0.5f;
        float halfDepth = playerConfig.deadZoneDepth * 0.5f;
        Vector3 move = Vector3.zero;

        if (offset.x > halfWidth) move.x = offset.x - halfWidth;
        else if (offset.x < -halfWidth) move.x = offset.x + halfWidth;

        if (offset.z > halfDepth) move.z = offset.z - halfDepth;
        else if (offset.z < -halfDepth) move.z = offset.z + halfDepth;

        focusPoint = focusPoint + move;
        focusPoint.y = target.position.y;   // 높이는 플레이어를 그대로 따라간다

        // 3. 카메라 자리 = 바라보는 점에서 카메라가 보는 방향의 반대로 distance만큼 물러난 곳
        transform.position = focusPoint - transform.forward * playerConfig.cameraDistance;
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
        float halfWidth = playerConfig.deadZoneWidth * 0.5f;
        float halfDepth = playerConfig.deadZoneDepth * 0.5f;
        Vector3 corner1 = center + new Vector3(-halfWidth, 0f, -halfDepth);
        Vector3 corner2 = center + new Vector3(halfWidth, 0f, -halfDepth);
        Vector3 corner3 = center + new Vector3(halfWidth, 0f, halfDepth);
        Vector3 corner4 = center + new Vector3(-halfWidth, 0f, halfDepth);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(corner1, corner2);
        Gizmos.DrawLine(corner2, corner3);
        Gizmos.DrawLine(corner3, corner4);
        Gizmos.DrawLine(corner4, corner1);
    }
}
