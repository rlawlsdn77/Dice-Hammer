using UnityEngine;

// 플레이어 기본 수치 (기획서 4-1, 5 PlayerConfig). 판 중에 바뀌는 값(현재 체력 · 칩 · 각인)은 여기 두지 않는다.
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [Header("체력")]
    public int maxHealth = 100;
    public float hurtInvincibleTime = 0.6f;   // 피격 후 무적
    public int maxBarrierLayers = 3;
    public int waveClearHeal = 10;

    [Header("이동")]
    public float moveSpeed = 6f;               // m/s
    public float swingMoveSpeedRate = 0.3f;    // 스윙 중 이동 배율
    public float moveAcceleration = 60f;       // m/s², 0.1초에 최고 속도
    public float moveDeceleration = 80f;       // m/s², 약 0.075초에 멈춤
    public float turnSpeed = 1080f;            // 모델이 바라보는 방향으로 도는 속도 (°/s)

    [Header("대시")]
    public float dashDistance = 3.5f;
    public float dashDuration = 0.2f;
    public float dashInvincibleTime = 0.15f;
    public float dashCooldown = 0.8f;

    [Header("카메라")]
    public float cameraPitch = 50f;            // 내려다보는 각
    public float cameraYaw = 45f;              // 방위
    public float viewHeight = 12f;             // 화면 세로 (m)
    public float viewHeightNormal = 15f;       // 설정 '보통'
    public float viewHeightWide = 22f;         // 설정 '넓게'
    public float wideMaxFollowDistance = 3f;   // '넓게'일 때 캐릭터 쪽으로 따라가는 최대 거리

    [Header("발밑 십자")]
    public float crossCellSize = 0.8f;         // 칸 하나 (m)
    public float crossCellSizeSmall = 0.6f;    // 설정 '작게'
    public float crossDimAlpha = 0.55f;        // 적이 올라섰을 때 십자 불투명도
}
