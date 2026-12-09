using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// 플레이어 이동 · 바라보는 방향 · 방향키 굴림 (기획서 3-1, 3-2, 3-4).
// 방향키 입력 버퍼 · 쿨다운 · 스윙 중 감속은 PlayerSwing을 만들 때 그쪽으로 옮긴다 (작업현황 4-1 7번).
public class PlayerController : MonoBehaviour
{
    public PlayerConfig playerConfig;
    public SwingConfig swingConfig;
    public CharacterController characterController;
    public PlayerDice playerDice;

    // 바라보는 방향으로 돌릴 Transform
    [SerializeField] private Transform body;

    // 인풋 액션 모음
    private InputAction moveAction;
    private InputAction rollAction;

    private Vector3 velocity;
    private float swingElapsedTime;   // 마지막 스윙 뒤 지난 시간

    // 입력 버퍼: 쿨다운 중에 누른 방향키를 기억해 뒀다가 쿨다운이 끝나면 굴린다
    private bool hasBufferedRoll = false;
    private Vector2Int bufferedRollDir;
    private float bufferedRollTime;

    // 바라보는 방향 = 마지막 이동 방향 (휘두르는 방향, 공격 범위 부채꼴 방향). 월드 기준, 길이 1
    public Vector3 Facing { get; private set; }

    // 스윙 시작 뒤 baseSwingDuration이 안 지났으면 스윙 중
    public bool IsSwinging => swingElapsedTime < swingConfig.baseSwingDuration;

    // 스윙 시작 뒤 swingCooldown이 안 지났으면 아직 다음 스윙을 못 한다
    private bool IsSwingCooldown => swingElapsedTime < swingConfig.swingCooldown;

    private void Awake()
    {
        // 인풋시스템에서 Move와 Roll 액션을 읽어온다
        moveAction = InputSystem.actions.FindAction("Move");
        rollAction = InputSystem.actions.FindAction("Roll");

        // 처음 바라보는 방향 = 화면 위쪽
        Facing = playerConfig.ScreenToWorld(Vector2.up);

        // 처음에는 바로 휘두를 수 있게 쿨다운이 다 지난 것으로 시작
        swingElapsedTime = swingConfig.swingCooldown;
    }

    private void Update()
    {
        swingElapsedTime += Time.deltaTime;
        UpdateMove();
        UpdateRoll();
    }

    private void UpdateMove()
    {
        // 1. 입력 읽기. 화면 기준 (x = 오른쪽, y = 위). 아주 조금 기운 스틱은 입력 없음으로 본다
        Vector2 input = moveAction.ReadValue<Vector2>();
        bool hasInput = input.magnitude > 0.1f;

        // 2. 바라보는 방향: 입력하면 바로 바뀐다 (멈춰도 마지막 방향 유지). 스윙 중에는 안 바뀐다
        if (hasInput && IsSwinging == false)
            Facing = playerConfig.ScreenToWorld(SnapTo8Directions(input));

        // 3. 이동: 지금 속도를 목표 속도 쪽으로 조금씩 바꾼다 (입력 있으면 가속, 없으면 감속)
        float speed = playerConfig.moveSpeed;
        if (IsSwinging)
            speed = speed * playerConfig.swingMoveSpeedRate;   // 스윙 중에는 느리게

        float rate = playerConfig.moveDeceleration;
        if (hasInput)
            rate = playerConfig.moveAcceleration;

        Vector3 targetVelocity = playerConfig.ScreenToWorld(input) * speed;   // 화면 기준 입력 → 월드 방향
        velocity = Vector3.MoveTowards(velocity, targetVelocity, rate * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);

        // 4. 모델을 바라보는 방향으로 turnSpeed만큼 조금씩 돌린다 (body가 없으면 안 돌림)
        if (body != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(Facing);
            body.rotation = Quaternion.RotateTowards(body.rotation, targetRotation, playerConfig.turnSpeed * Time.deltaTime);
        }
    }

    // 바라보는 방향은 8방향
    // 비스듬한 값이 들어와도 가장 가까운 8방향 중 하나로 맞춘다. 결과는 길이 1인 방향 (화면 기준)
    // 축마다 많이 기울었으면 1 또는 -1, 조금 기울었으면 0으로 본다 (0.38 ≈ 22.5°, 8방향의 경계)
    private Vector2 SnapTo8Directions(Vector2 input)
    {
        Vector2 dir = input.normalized;

        float x = 0f;
        if (dir.x > 0.38f) x = 1f;
        else if (dir.x < -0.38f) x = -1f;

        float y = 0f;
        if (dir.y > 0.38f) y = 1f;
        else if (dir.y < -0.38f) y = -1f;

        return new Vector2(x, y).normalized;   // 대각선도 길이 1로
    }

    private void UpdateRoll()
    {
        // 이번 프레임에 누른 방향키가 있으면 버퍼에 기억 (나중에 누른 키가 덮어씀)
        Vector2Int pressedDir = ReadPressedRollDirection();
        if (pressedDir != Vector2Int.zero)
        {
            hasBufferedRoll = true;
            bufferedRollDir = pressedDir;
            bufferedRollTime = Time.time;
        }

        if (hasBufferedRoll == false || IsSwingCooldown)
            return;

        hasBufferedRoll = false;

        // 너무 오래전에 누른 키는 버린다
        if (Time.time - bufferedRollTime > swingConfig.inputBufferTime)
            return;

        swingElapsedTime = 0f;
        playerDice.Roll(bufferedRollDir);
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
}
