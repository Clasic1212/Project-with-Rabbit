using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{
    public float speed;
    public float dashPosition = 1;
    private Vector2 _moveDir;
    private Vector2 _lastMoveDir;
    
    public void OnMove(InputAction.CallbackContext context) //Player Move
    {
        _moveDir = context.ReadValue<Vector2>();
        if(context.performed) _lastMoveDir = _moveDir; // коли змінюється напрям, зберігати
    }
  
    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.started) //Player Dash 
        {
            transform.Translate(_moveDir.normalized * dashPosition, Space.World);
        }
    }

    void Update()
    {
        transform.Translate(_moveDir * Time.deltaTime * speed);
    }

    public Vector2 GetBodyDir()
    {
        return _lastMoveDir;
    }
}
