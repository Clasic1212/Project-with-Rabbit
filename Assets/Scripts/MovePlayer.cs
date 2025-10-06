using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{
    public float speed;
    public float dashPosition = 1;
    private Vector2 move = new Vector2();
    public void OnMove(InputAction.CallbackContext context) //Player Move
    {
        move = context.ReadValue<Vector2>();
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started) //Player Atack 
        {
            Debug.Log("Attack");
        }
    }
    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.started) //Player Dash 
        {
            transform.Translate(move.normalized * dashPosition, Space.World);
        }
    }
    void Start()
    {

    }


    void Update()
    {
        transform.Translate(move * Time.deltaTime * speed);
    }
}
