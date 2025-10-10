using System;
using PrimeTween;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ContainerInteractable : MonoBehaviour
{
    [SerializeField] private int durability = 3;

    private ItemContainer _itemContainer;


    private void Awake()
    {
        _itemContainer = GetComponent<ItemContainer>();
    }

    public void DoDamage()
    {
        durability--;
        if (durability <= 0)
        {
            DestroyContainer();
            return;
        }

        // animations
        Tween.ShakeLocalPosition(transform, new Vector3(.2f, .2f, 0), 0.3f);
        Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 10), .3f);
    }

    private void DestroyContainer()
    {
        // get stored items into world
        var itemStacks = _itemContainer.GetItems();
        foreach (var itemStack in itemStacks)
        {
            for (int i = 0; i < itemStack.amount; i++)
            {
                var worldItem = Instantiate(itemStack.item.worldPrefab, transform.position, Quaternion.identity);
                worldItem.GetComponent<ItemPhysics>().DoDrop();
            }
        }
        
        Destroy(gameObject);
    }
}
