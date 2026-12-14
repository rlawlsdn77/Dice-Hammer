using UnityEngine;

// 플레이어 체력 · 이동 · 대시 · 카메라 · 십자 수치.
// 지금 코드가 쓰는 값만 둔다.
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [Header("체력")]
    public float maxHealth = 100f;
    public float hurtInvincibleTime = 0.6f;    // 초, 맞은 뒤 무적
    public float barrierBreakInvincibleTime = 0.3f;   // 초, 보호막이 공격을 막고 깨진 뒤 무적 (깜빡임 없음)
    public float waveClearHeal = 10f;          // 웨이브를 클리어하면 채우는 체력

    [Header("이동")]
    public float inputDeadZone = 0.1f;         // 이보다 작게 기운 입력(스틱)은 입력 없음으로 봄
    public float moveSpeed = 6f;               // m/s
    public float swingMoveSpeedRate = 0.3f;    // 스윙 중 이동 배율
    public float moveAcceleration = 60f;       // m/s², 0.1초에 최고 속도
    public float moveDeceleration = 80f;       // m/s², 약 0.075초에 멈춤
    public float turnSpeed = 1080f;            // 모델이 바라보는 방향으로 도는 속도 (°/s)

    [Header("대시")]
    public float dashDistance = 3.5f;          // m
    public float dashDuration = 0.2f;          // 초
    public float dashInvincibleTime = 0.15f;   // 초, 대시 시작부터 무적
    public float dashCooldown = 0.8f;          // 초, 대시 시작부터 셈

    [Header("밀려남 (방패병 밀치기)")]
    public float pushTime = 0.2f;              // 밀려나는 시간 (초). 이 시간 동안 같은 속도로 밀려남

    [Header("카메라")]
    public float cameraPitch = 50f;            // 내려다보는 각
    public float viewHeight = 15f;             // 화면 세로 (m)
    public float deadZoneWidth = 8f;           // 데드존 화면 가로 방향(X) 폭 (바닥 기준 m). 이 안에서는 카메라가 안 따라감
    public float deadZoneDepth = 4.5f;         // 데드존 화면 세로 방향(Z) 길이 (바닥 기준 m)
    public float cameraDistance = 30f;         // 플레이어에서 카메라까지 (m). 정사영이라 화면 크기와 상관없고 벽 · 적이 안 잘릴 만큼만

    [Header("발밑 십자")]
    public float crossCellSize = 0.8f;         // 칸 하나 (m)
}
