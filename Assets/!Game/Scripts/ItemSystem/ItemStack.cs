using UnityEngine;

public class ItemStack
{
    public ItemDataSO item;
    public int amount;

    public ItemStack(ItemDataSO item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
}
