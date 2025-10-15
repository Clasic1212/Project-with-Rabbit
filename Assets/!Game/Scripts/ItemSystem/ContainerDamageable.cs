using System;
using PrimeTween;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ContainerDamageable : EntityDamageable
{
    private ItemContainer _itemContainer;


    private void Awake()
    {
        _itemContainer = GetComponent<ItemContainer>();
    }

    private void DropAllItems()
    {
        // spawn stored items
        var itemStacks = _itemContainer.GetItems();
        foreach (var itemStack in itemStacks)
        {
            for (int i = 0; i < itemStack.amount; i++)
            {
                var worldItem = Instantiate(itemStack.item.worldPrefab, transform.position, Quaternion.identity);
                worldItem.GetComponent<ItemPhysics>().DoDrop();
            }
        }
    }
    
    
    // overriden methods
    protected override void GetDestroyed()
    {
        DropAllItems();
        Destroy(gameObject);
    }

    protected override void PlayDamageAnimations()
    {
        Tween.ShakeLocalPosition(transform, new Vector3(.2f, .2f, 0), 0.3f);
        Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 10), .3f);
    }
}
