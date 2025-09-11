using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class Hero : MonoBehaviour
{
    public static Hero Instance { get; private set; }
    //private чтобы не каждый метод имел к нему доступ, без public меньше и легче связывать
    private Rigidbody2D rb;

    [SerializeField] private float speed = 5f; //директива позволяет появится настройке в unity , но не меняется при вводе в unity

    //Состояние покоя
    private float minSpeed = 0.1f;
    private bool isRunning = false;

    /// <summary>
    /// встроенная функция в Unity , запускается до Start
    /// </summary>
    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }
    
   

    /// <summary>
    /// В отличие от Update вызывается не каждый кадр (вызывается каждые 0.02 )
    /// </summary>
    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVector();

        //inputVector = inputVector.normalized;

        rb.MovePosition(rb.position + inputVector * Time.fixedDeltaTime * speed); //фиксим скорость благодаря 0.02

        if (Mathf.Abs(inputVector.x) > minSpeed || Mathf.Abs(inputVector.y) > minSpeed)
            isRunning = true;
        else isRunning = false;

    }

    public bool IsRunning() => isRunning;

    public Vector3 GetScreenPlayerPosition()
    {
        Vector3 playerScreenPos = Camera.main.WorldToScreenPoint(transform.position);
        return playerScreenPos;
    }
}
/* Vector2 inputVector = new Vector2(0, 0); //сохранение позиции игрока
      if (Input.GetKey(KeyCode.W)) 
      {
          inputVector.y = 1f;
      }
      if (Input.GetKey(KeyCode.S))
      {
          inputVector.y = -1f;
      }
      if (Input.GetKey(KeyCode.A))
      {
          inputVector.x = -1f;
      }
      if (Input.GetKey(KeyCode.D))
      {
          inputVector.x = 1f;
      }

     2*/