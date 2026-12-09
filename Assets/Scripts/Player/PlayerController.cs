using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerController : MonoBehaviour
{
    public PlayerConfig playerConfig;
    public SwingConfig swingConfig;
    public CharacterController characterController;
    public PlayerDice playerDice;

    // 바라보는 방향으로 돌릴 Transform
    [SerializeField] private Transform body;

    private InputAction moveAction;
    private InputAction rollAction;

    private Vector3 velocity;
    private float swingElapsedTime = float.MaxValue;   // 마지막 스윙 뒤 지난 시간

    // 입력 버퍼: 쿨다운 중에 누른 방향키를 기억해 뒀다가 쿨다운이 끝나면 굴린다
    private bool hasBufferedRoll = false;
    private Vector2Int bufferedRollDir;
    private float bufferedRollTime;

    // 바라보는 방향 = 마지막 이동 방향 (휘두르는 방향, 공격 범위 부채꼴 방향)
    public Vector3 Facing { get; private set; } = Vector3.forward;

    // 스윙 틱이 스윙 대기시간보다 작으면 True(== 스윙 중이다)
    public bool IsSwinging => swingElapsedTime < swingConfig.baseSwingDuration;

    // 마지막 스윙 뒤 쿨다운이 아직 안 지났으면 True(== 아직 못 휘두른다)
    private bool IsSwingCooldown => swingElapsedTime < swingConfig.swingCooldown;

    private void Awake()
    {
        // 인풋시스템에서 Move와 Roll 액션을 읽어온다
        moveAction = InputSystem.actions.FindAction("Move");
        rollAction = InputSystem.actions.FindAction("Roll");
    }

    private void Update()
    {
        swingElapsedTime += Time.deltaTime; // 스윙 틱 재기
        UpdateMove();
        UpdateRoll();
    }

    private void UpdateMove()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 inputDir = new Vector3(input.x, 0f, input.y);
        bool hasInput = inputDir.sqrMagnitude > 0.01f;

        // 조준은 가속과 상관없이 바로 바뀐다 (멈춰도 마지막 방향 유지).
        // 스윙 중에는 이동해도 돌지 않는다 (기획서 3-4)
        if (hasInput && IsSwinging == false)
            Facing = inputDir.normalized;

        // 스윙 중에는 느리게
        float speed = playerConfig.moveSpeed;
        if (IsSwinging)
            speed *= playerConfig.swingMoveSpeedRate;

        // 입력이 있으면 가속, 없으면 감속
        float rate = playerConfig.moveDeceleration;
        if (hasInput)
            rate = playerConfig.moveAcceleration;

        // 지금 속도를 목표 속도 쪽으로 rate만큼 조금씩 바꾼다
        Vector3 targetVelocity = inputDir * speed;
        velocity = Vector3.MoveTowards(velocity, targetVelocity, rate * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);    

        // 모델을 바라보는 방향으로 turnSpeed만큼 조금씩 돌린다
        if (body != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(Facing);
            body.rotation = Quaternion.RotateTowards(body.rotation, targetRotation, playerConfig.turnSpeed * Time.deltaTime);
        }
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

            // input system에 바인딩된 이름과 동일하면 해당 방향 출력 
            if (partName == "up") result = Vector2Int.up;
            else if (partName == "down") result = Vector2Int.down;
            else if (partName == "left") result = Vector2Int.left;
            else if (partName == "right") result = Vector2Int.right;
        }

        return result;
    }
}
