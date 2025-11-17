using System;
using UnityEngine;

public abstract class EntityDamageable : MonoBehaviour
{
    [SerializeField] private int health;

    public void GetDamaged(int amount = 1)
    {
        PlayDamageAnimations();
        
        if(health < 0) return;
        
        health -= amount;
        if (health <= 0)
        {
            GetDestroyed();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("PlayerWeapon")) return;
        
        GetDamaged();
    }

    protected abstract void GetDestroyed();
    protected abstract void PlayDamageAnimations();
}
