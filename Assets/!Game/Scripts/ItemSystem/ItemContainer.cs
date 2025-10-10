using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class ItemContainer : MonoBehaviour
{
    [SerializeField] private ItemDataSO[] possibleLoot;
    private ItemStack[] _items;


    private void Start()
    {
        GenerateRandomItems(possibleLoot, 2);
    }

    public ItemStack[] GetItems()
    {
        return _items;
    }

    public void GenerateRandomItems(ItemDataSO[] possibleItems, int amount)
    {
        _items = new ItemStack[amount];

        for (int i = 0; i < amount; i++)
        {
            var randomItem = possibleItems[Random.Range(0, possibleItems.Length)];
            _items[i] = new ItemStack(randomItem, Random.Range(1, 3));
        }
    }
}
