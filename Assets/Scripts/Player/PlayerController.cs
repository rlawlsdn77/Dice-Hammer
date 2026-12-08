using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerConfig playerConfig;
    public SwingConfig swingConfig;
    public CharacterController characterController;
    public PlayerDice playerDice;

    private InputAction moveAction;

    // 방향키 4개를 각각 버튼 액션으로 읽는다 (한 번 누름 = 한 번 굴림, 다른 키를 누른 채 눌러도 잡힘)
    private InputAction[] rollActions;
    private static readonly Vector2Int[] RollDirections =
        { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    // 마지막 굴림 뒤 지난 시간. 스윙(PlayerSwing)이 생기기 전까지 스윙 시간을 굴림 간격으로 쓴다
    private float timeSinceRoll = float.MaxValue;

    // 바라보는 방향 = 마지막 이동 방향 (휘두르는 방향, 공격 범위 부채꼴 방향)
    public Vector3 Facing { get; private set; } = Vector3.forward;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rollActions = new[]
        {
            InputSystem.actions.FindAction("RollUp"),
            InputSystem.actions.FindAction("RollRight"),
            InputSystem.actions.FindAction("RollDown"),
            InputSystem.actions.FindAction("RollLeft"),
        };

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

        timeSinceRoll += Time.deltaTime;
        if (timeSinceRoll < swingConfig.baseSwingDuration)
            return;

        for (int i = 0; i < rollActions.Length; i++)
        {
            if (rollActions[i].WasPressedThisFrame())
            {
                timeSinceRoll = 0f;
                playerDice.Roll(RollDirections[i]);
                break;
            }
        }
    }
}
