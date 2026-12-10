using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// 플레이어 입력을 받아 이동(UpdateMove)과 스윙(UpdateSwing)을 처리한다.
// 휘두르는 동작 · 판정 · 조합은 PlayerSwing이 하고, 여기서는 언제 휘두를지만 정한다.
public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private SwingConfig swingConfig;   // 입력 버퍼 시간

    // 바라보는 방향으로 돌릴 Transform
    [SerializeField] private Transform body;

    private CharacterController characterController;
    private PlayerSwing playerSwing;
    
    private InputAction moveAction;
    private InputAction rollAction;
    private InputAction dashAction;
    
    private Vector3 velocity;

    // 입력 버퍼: 쿨다운 중에 누른 방향키를 기억해 뒀다가 쿨다운이 끝나면 휘두른다
    private Vector2Int bufferedRollDir;   // (0, 0)이면 비어 있음
    private float bufferedRollTime;

    // 바라보는 방향 = 마지막 이동 방향 (휘두르는 방향, 공격 범위 부채꼴 방향). 월드 기준, 길이 1
    public Vector3 Facing { get; private set; }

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

        // 인풋시스템에서 이동(WASD) · 굴림(방향키) 액션을 읽어온다
        moveAction = InputSystem.actions.FindAction("Move");
        rollAction = InputSystem.actions.FindAction("Roll");
        dashAction = InputSystem.actions.FindAction("Dash");

        // 처음 바라보는 방향 = 화면 위쪽 (+Z)
        Facing = Vector3.forward;
    }


    public float dashTick = 0;
    
    private void Update()
    {
        // 이동을 먼저 해야 이번 프레임에 바꾼 방향으로 휘두른다
        UpdateMove();
        UpdateSwing();
        
        dashTick += Time.deltaTime;
        
        if (dashAction.ReadValue<float>() > 0.1f && dashTick > playerConfig.dashCoolTime)
        {
            dashTick = 0;
            transform.Translate(Facing * Time.deltaTime * playerConfig.dashSpeed);
        }
    }

    // WASD 화면 기준 이동과 바라보는 방향(8방향)
    private void UpdateMove()
    {
        // 1. 입력 읽기. 화면 기준 (x = 오른쪽, y = 위). 아주 조금 기운 스틱은 입력 없음으로 본다
        Vector2 input = moveAction.ReadValue<Vector2>();
        bool hasInput = input.magnitude > 0.1f;
        bool isSwinging = playerSwing.IsSwinging;

        // 2. 바라보는 방향: 입력하면 바로 바뀐다 (멈춰도 마지막 방향 유지). 스윙 중에는 안 바뀐다
        if (hasInput && isSwinging == false)
            Facing = ToFloorDirection(SnapTo8Directions(input));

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

        // 4. 모델을 바라보는 방향으로 turnSpeed만큼 조금씩 돌린다 (body가 없으면 안 돌림)
        if (body != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(Facing);
            body.rotation = Quaternion.RotateTowards(body.rotation, targetRotation, playerConfig.turnSpeed * Time.deltaTime);
        }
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

        // 2. 쿨다운이 끝났고 버퍼에 키가 있으면 휘두른다. 너무 오래전에 누른 키는 버린다
        bool hasBufferedRoll = bufferedRollDir != Vector2Int.zero;
        if (hasBufferedRoll && playerSwing.CanSwing)
        {
            if (Time.time - bufferedRollTime <= swingConfig.inputBufferTime)
                playerSwing.Swing(bufferedRollDir);
            bufferedRollDir = Vector2Int.zero;   // 버퍼 비우기
        }

        // 3. 스윙 진행 (판정 · 조합)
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

    // 바라보는 방향은 8방향
    // Atan2 쓰는 이유 : (1,1)과 (-1,-1)은 기울기가 모두 1이기 때문에 어느 방향으로 가는지 모름
    private Vector2 SnapTo8Directions(Vector2 input)
    {
        float angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;   // 오른쪽 = 0°, 위 = 90°
        float snappedAngle = Mathf.Round(angle / 45f) * 45f;

        float radian = snappedAngle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radian), Mathf.Sin(radian));
    }
}
