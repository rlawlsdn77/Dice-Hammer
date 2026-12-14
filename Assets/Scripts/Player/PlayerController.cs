using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// 플레이어 입력을 받아 대시(UpdateDash) · 이동(UpdateMove) · 스윙(UpdateSwing)을 처리한다.
// 휘두르는 동작 · 판정 · 피해 · 조합은 PlayerSwing이 하고, 여기서는 언제 휘두를지만 정한다.
public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private SwingConfig swingConfig;   // 입력 버퍼 시간

    // 바라보는 방향으로 돌릴 Transform
    [SerializeField] private Transform body;

    // 대시 중에 통과하는 레이어 (Enemy). 레일 등 나머지에는 그대로 막힌다
    [SerializeField] private LayerMask dashPassLayers;

    private CharacterController characterController;
    private PlayerSwing playerSwing;

    private InputAction moveAction;
    private InputAction rollAction;
    private InputAction dashAction;

    private Vector3 velocity;

    // 입력 버퍼: 쿨다운 중에 누른 방향키를 기억해 뒀다가 쿨다운이 끝나면 휘두른다
    private Vector2Int bufferedRollDir;   // (0, 0)이면 비어 있음
    private float bufferedRollTime;

    private float dashElapsedTime;   // 마지막 대시 시작 뒤 지난 시간
    private Vector3 dashDirection;   // 이번 대시 방향 (월드, 길이 1)

    private Vector3 pushVelocity;    // 밀려나는 속도 (m/s, 방패병 밀치기)
    private float pushRemainTime;    // 0보다 크면 밀려나는 중 (조작은 그대로 됨)

    // 대시 시작 뒤 dashDuration이 안 지났으면 대시 중
    public bool IsDashing => dashElapsedTime < playerConfig.dashDuration;

    // 대시 시작 뒤 dashInvincibleTime이 안 지났으면 무적 (PlayerHealth가 봄)
    public bool IsDashInvincible => dashElapsedTime < playerConfig.dashInvincibleTime;

    // 대시 쿨다운이 얼마나 찼는지 (0 = 방금 대시, 1 = 다시 대시할 수 있음). 왼쪽 아래 대시 바가 봄
    public float DashReadyRatio => Mathf.Clamp01(dashElapsedTime / playerConfig.dashCooldown);

    // 바라보는 방향 = 마지막 이동 방향 (휘두르는 방향, 공격 범위 부채꼴 방향). 월드 기준, 길이 1
    public Vector3 Facing { get; private set; }

    // 대시를 시작할 때마다 알림. 플레이 기록(PlayLog)이 받는다
    public event System.Action OnDashed;

    // 발 위치 (CharacterController 바닥 가운데). 플레이어 피벗은 몸 가운데라서 따로 구한다
    public Vector3 FootPosition
    {
        get
        {
            Bounds bounds = characterController.bounds;
            return new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        }
    }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerSwing = GetComponent<PlayerSwing>();

        // 인풋시스템에서 이동(WASD) · 굴림(방향키) · 대시(Space) 액션을 읽어온다
        moveAction = InputSystem.actions.FindAction("Move");
        rollAction = InputSystem.actions.FindAction("Roll");
        dashAction = InputSystem.actions.FindAction("Dash");

        // 처음 바라보는 방향 = 화면 위쪽 (+Z)
        Facing = Vector3.forward;

        // 처음에는 바로 대시할 수 있게 쿨다운이 다 지난 것으로 시작
        dashElapsedTime = playerConfig.dashCooldown;
    }

    private void Update()
    {
        // 대시 → 이동 → 몸 돌리기 → 스윙 순서. 이동을 먼저 해야 이번 프레임에 바꾼 방향으로 휘두른다
        // 할지 말지(예: 대시 중에는 이동 안 함)는 각 함수 안에서 정한다
        UpdatePush();
        UpdateDash();
        UpdateMove();
        RotateBody();
        UpdateSwing();
    }

    // Space를 누른 순간 대시 시작. dashDuration 동안 dashDistance만큼 간다 (CharacterController라 벽에 막히고, 적은 통과)
    private void UpdateDash()
    {
        float prevElapsedTime = dashElapsedTime;
        dashElapsedTime += Time.deltaTime;

        // 1. 누른 순간 + 쿨다운 끝 + 스윙 중 아님이면 시작. 방향 = 이동 입력 방향(8방향), 없으면 바라보는 방향
        bool canDash = dashElapsedTime >= playerConfig.dashCooldown && playerSwing.IsSwinging == false;
        if (dashAction.WasPressedThisFrame() && canDash)
        {
            Vector2 input = moveAction.ReadValue<Vector2>();
            if (input.magnitude > playerConfig.inputDeadZone)
                Facing = SnapTo8Directions(input);   // 대시 중에는 대시 방향을 바라봄

            dashDirection = Facing;
            dashElapsedTime = 0f;
            characterController.excludeLayers = dashPassLayers;   // 대시 동안 적과 부딪히지 않음
            OnDashed?.Invoke();
            return;   // 이번 프레임은 시작만, 다음 프레임부터 움직인다
        }

        // 2. 이번 프레임 중 대시 시간 안에 든 만큼만 일정한 속도로 이동 (프레임레이트가 달라도 정확히 dashDistance)
        float dashTime = Mathf.Min(dashElapsedTime, playerConfig.dashDuration) - Mathf.Min(prevElapsedTime, playerConfig.dashDuration);
        if (dashTime > 0f)
        {
            float dashSpeed = playerConfig.dashDistance / playerConfig.dashDuration;
            characterController.Move(dashDirection * dashSpeed * dashTime);
        }

        // 3. 대시가 끝나면 다시 적과 부딪힌다. 적과 겹친 채 끝났으면 밀어낸다
        if (IsDashing == false && characterController.excludeLayers.value != 0)
        {
            characterController.excludeLayers = 0;
            PushOutOfDashPassLayers();
        }
    }

    // 적에게 밀려남: direction 쪽으로 distance m를 pushTime 동안 같은 속도로 (레일에 막힘). 조작은 그대로 됨
    public void Push(Vector3 direction, float distance)
    {
        direction.y = 0f;
        pushVelocity = direction.normalized * (distance / playerConfig.pushTime);
        pushRemainTime = playerConfig.pushTime;
    }

    private void UpdatePush()
    {
        if (pushRemainTime <= 0f)
            return;

        float moveTime = Mathf.Min(Time.deltaTime, pushRemainTime);
        characterController.Move(pushVelocity * moveTime);
        pushRemainTime -= Time.deltaTime;
    }

    // 대시로 통과한 적과 겹쳐 있으면 겹친 만큼 바닥 방향으로 밀어낸다 (CharacterController끼리는 겹친 채로는 서로 밀어내지 않음)
    private void PushOutOfDashPassLayers()
    {
        Collider[] overlaps = Physics.OverlapSphere(transform.position, characterController.radius, dashPassLayers);

        foreach (Collider other in overlaps)
        {
            CharacterController otherBody = other as CharacterController;
            if (otherBody == null)
                continue;

            // 적 → 플레이어 방향 (높이 차이 무시). 중심이 거의 같으면 대시 방향으로
            Vector3 away = transform.position - other.transform.position;
            away.y = 0f;
            float overlap = characterController.radius + otherBody.radius - away.magnitude;
            if (overlap <= 0f)
                continue;

            Vector3 pushDirection = dashDirection;
            if (away.sqrMagnitude > 0.0001f)
                pushDirection = away.normalized;

            characterController.Move(pushDirection * overlap);
        }
    }

    // WASD 화면 기준 이동과 바라보는 방향(8방향). 대시 중에는 하지 않는다
    private void UpdateMove()
    {
        // 대시 중에는 대시가 움직이므로 WASD 이동 안 함 (속도도 대시 전 그대로 둔다)
        if (IsDashing)
            return;

        // 1. 입력 읽기. 화면 기준 (x = 오른쪽, y = 위). 아주 조금 기운 스틱은 입력 없음으로 본다
        Vector2 input = moveAction.ReadValue<Vector2>();
        bool hasInput = input.magnitude > playerConfig.inputDeadZone;
        bool isSwinging = playerSwing.IsSwinging;

        // 2. 바라보는 방향: 입력하면 바로 바뀐다 (멈춰도 마지막 방향 유지). 스윙 중에는 안 바뀐다
        if (hasInput && isSwinging == false)
            Facing = SnapTo8Directions(input);

        // 3. 이동: 지금 속도를 목표 속도 쪽으로 조금씩 바꾼다 (입력 있으면 가속, 없으면 감속)
        float speed = playerConfig.moveSpeed;
        if (isSwinging)
            speed = speed * playerConfig.swingMoveSpeedRate;   // 스윙 중에는 느리게

        float rate = playerConfig.moveDeceleration;
        if (hasInput)
            rate = playerConfig.moveAcceleration;

        Vector3 targetVelocity = ToFloorDirection(input) * speed;
        velocity = Vector3.MoveTowards(velocity, targetVelocity, rate * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
    }

    // 모델을 바라보는 방향으로 turnSpeed만큼 조금씩 돌린다 (body가 없으면 안 돌림)
    private void RotateBody()
    {
        if (body == null)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(Facing);
        body.rotation = Quaternion.RotateTowards(body.rotation, targetRotation, playerConfig.turnSpeed * Time.deltaTime);
    }

    // 방향키를 버퍼에 담았다가, 휘두를 수 있게 되면 PlayerSwing에 휘두르라고 한다
    private void UpdateSwing()
    {
        // 1. 이번 프레임에 누른 방향키가 있으면 버퍼에 기억 (나중에 누른 키가 덮어씀)
        Vector2Int pressedDir = ReadPressedRollDirection();
        if (pressedDir != Vector2Int.zero)
        {
            bufferedRollDir = pressedDir;
            bufferedRollTime = Time.time;
        }

        // 2. 대시 중에는 휘두르지 않고, 버퍼에 든 키는 대시가 끝날 때까지 둔다 (버퍼 시간이 흐르지 않음)
        bool hasBufferedRoll = bufferedRollDir != Vector2Int.zero;
        if (hasBufferedRoll && IsDashing)
            bufferedRollTime = Time.time;

        // 3. 쿨다운이 끝났고 버퍼에 키가 있으면 휘두른다. 너무 오래전에 누른 키는 버린다
        if (hasBufferedRoll && playerSwing.CanSwing && IsDashing == false)
        {
            if (Time.time - bufferedRollTime <= swingConfig.inputBufferTime)
            {
                // 자동 조준: 앞쪽 가까운 적 쪽으로 휘두르고, 그쪽을 바라본다 (스윙 중에는 이동해도 안 바뀜)
                Facing = playerSwing.GetAimDirection(Facing);
                playerSwing.Swing(bufferedRollDir, Facing);
            }
            bufferedRollDir = Vector2Int.zero;   // 버퍼 비우기
        }

        // 4. 스윙 진행 (판정 · 피해 · 조합)
        playerSwing.Tick();
    }

    // 이번 프레임에 새로 누른 방향키의 방향. 없으면 (0, 0)
    // Roll 액션의 값(Vector2)은 키 4개를 합친 값이라 ↑를 누른 채 →를 누르면 새로 누른 걸 알 수 없다.
    // 그래서 Roll에 묶인 키를 하나씩 직접 본다.
    private Vector2Int ReadPressedRollDirection()
    {
        Vector2Int result = Vector2Int.zero;

        foreach (InputControl control in rollAction.controls)
        {
            ButtonControl key = control as ButtonControl;
            if (key == null || key.wasPressedThisFrame == false)
                continue;

            // 이 키가 묶인 바인딩의 이름(up / down / left / right)으로 방향을 정한다
            int bindingIndex = rollAction.GetBindingIndexForControl(key);
            string partName = rollAction.bindings[bindingIndex].name;

            if (partName == "up") result = Vector2Int.up;
            else if (partName == "down") result = Vector2Int.down;
            else if (partName == "left") result = Vector2Int.left;
            else if (partName == "right") result = Vector2Int.right;
        }

        return result;
    }

    // 화면 기준 입력(x = 오른쪽, y = 위) → 바닥 방향. 카메라가 옆으로 돌지 않아서 화면 오른쪽 = +X, 화면 위 = +Z
    private Vector3 ToFloorDirection(Vector2 input)
    {
        return new Vector3(input.x, 0f, input.y);
    }

    // 화면 기준 입력 → 바라보는 방향(바닥 8방향, 길이 1)
    // Atan2 쓰는 이유 : (1,1)과 (-1,-1)은 기울기가 모두 1이기 때문에 어느 방향으로 가는지 모름
    private Vector3 SnapTo8Directions(Vector2 input)
    {
        float angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;   // 오른쪽 = 0°, 위 = 90°
        float snappedAngle = Mathf.Round(angle / 45f) * 45f;

        float radian = snappedAngle * Mathf.Deg2Rad;
        return ToFloorDirection(new Vector2(Mathf.Cos(radian), Mathf.Sin(radian)));
    }
}
