using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// одиночный класс, больше такого не будет
/// </summary>
public class GameInput : MonoBehaviour
{
    /// <summary>
    /// свойство static - относится к классу
    /// </summary>
    public static GameInput Instance { get; private set; }

    private PlayerInputActions playerInputActions;

    /// <summary>
    /// встроенная функция в Unity , запускается до Start
    /// </summary>
    private void Awake()
    {
        Instance = this;

        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
    }

    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();

        return inputVector;
    }

    public Vector3 GetMousePosition()
    {
        Vector3 pos = Mouse.current.position.ReadValue();
        return pos;
    }
}
