using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwordCombat : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
    private InputAction _attackAction;
    private MovePlayer _movementScript;
    
    [SerializeField] private Transform weaponParent;
    private Animator _weaponBaseAnimator;
    private Transform _weapon;
    private SpriteRenderer _weaponSpriteRenderer;
    
    private bool _attacking;
    
    private static readonly int Attack = Animator.StringToHash("attack");


    private void OnEnable()
    {
        inputActionAsset.FindActionMap("Player").Enable();
    }

    private void Awake()
    {
        _movementScript = GetComponent<MovePlayer>();
        _weaponBaseAnimator = weaponParent.GetComponentInChildren<Animator>(true);
        _weapon = weaponParent.GetChild(0).GetChild(0);
        _weaponSpriteRenderer = _weapon.GetComponent<SpriteRenderer>();

        _attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        if (_attackAction.WasPressedThisFrame())
        {
            DoAttack();
        }

        // рендерити зброю за гравцем якщо зброя вище середини
        if (_attacking)
        {
            UpdateWeaponRenderer(-_weapon.up);
        }
    }

    // +get body orientation (north/east/south/west)
    // +rotate weaponParent
    // +turn on weapon object
    // +enable weaponBase animation
    // +inflict damage in front of body
    // +turn weaponExample off when anim complete
    // turn off movement when attacking
    
    private void DoAttack()
    {
        _attacking = true;
        
        Vector2 dir = _movementScript.GetBodyDir(); // напрямок (вектор) погляду
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; // вектор до кута в градусах
        angle += 90f;
        angle = Mathf.Round(angle / 90f) * 90f; // округлення кута до кратності 90
        weaponParent.rotation = Quaternion.Euler(0f, 0f, angle); // поворот зброї в сторону погляду
        
        _weaponSpriteRenderer.sortingOrder = 0; // інколи при атаці вправо зброя з'являється зверху
        weaponParent.GetChild(0).gameObject.SetActive(true);
        _weaponBaseAnimator.SetTrigger(Attack);
    }

    private void UpdateWeaponRenderer(Vector2 look)
    {
        _weaponSpriteRenderer.sortingOrder = look.y > 0 ? 0 : 1;
    }

    public void EndAttack()
    {
        _attacking = false;
        weaponParent.GetChild(0).gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        inputActionAsset.FindActionMap("Player").Disable();
    }
}
