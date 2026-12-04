using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerStat playerStat;

    public CharacterController characterController;

    private InputAction moveAction;

    #region Unity Methods

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }
    
    private void Start()
    {
        
    }

    private void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        Vector3 dir = new Vector3(input.x, 0f, input.y);
        characterController.Move(dir * playerStat.Speed * Time.deltaTime);
    }

    #endregion
}
