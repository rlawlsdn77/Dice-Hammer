using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerConfig playerConfig;
    public SwingConfig swingConfig;
    public CharacterController characterController;
    public PlayerDice playerDice;

    private InputAction moveAction;
    private InputAction rollAction;

    private float swingElapsedTime = 0f;   // 마지막 스윙 뒤 지난 시간. baseSwingDuration보다 커야 다음 스윙

    // 바라보는 방향 = 마지막 이동 방향 (휘두르는 방향, 공격 범위 부채꼴 방향)
    public Vector3 Facing { get; private set; } = Vector3.forward;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rollAction = InputSystem.actions.FindAction("Roll");

        // 인스펙터에서 연결 안 했으면 같은 오브젝트에서 찾고, 없으면 추가
        if (playerDice == null && TryGetComponent(out playerDice) == false)
            playerDice = gameObject.AddComponent<PlayerDice>();
    }

    private void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 move = new Vector3(input.x, 0f, input.y);
        characterController.Move(move * (playerConfig.moveSpeed * Time.deltaTime));

        // 입력이 있을 때만 갱신 (멈춰도 마지막 방향 유지)
        if (move.sqrMagnitude > 0.01f)
            Facing = move.normalized;

        swingElapsedTime += Time.deltaTime;

        if (rollAction.WasPressedThisFrame() && swingElapsedTime > swingConfig.baseSwingDuration)
        {
            swingElapsedTime = 0f;

            // InputSystem 출력값을 Int형으로 변환 후 Roll() 매개변수에 입력
            // 위 (0,1) 아래 (0, -1) 오른쪽 (1, 0) 왼쪽 (-1, 0)
            Vector2Int rollDir = Vector2Int.RoundToInt(rollAction.ReadValue<Vector2>());
            playerDice.Roll(rollDir);
        }
    }
}
