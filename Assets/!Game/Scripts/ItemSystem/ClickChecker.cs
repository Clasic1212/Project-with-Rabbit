using UnityEngine;
using UnityEngine.InputSystem;

public class ClickChecker : MonoBehaviour
{
    [SerializeField] private InputActionReference clickAction;
    
    
    private void Awake()
    {
        clickAction.action.performed += ctx =>
        {
            if (ctx.control.IsPressed())
                CheckForClick();
        };
    }

    private void CheckForClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null)
        {
            var container = hit.collider.gameObject.GetComponent<ContainerDamageable>();
            if (container != null)
            {
                container.GetDamaged();
            }
        }
    }

}
