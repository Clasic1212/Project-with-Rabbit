using UnityEngine;

[CreateAssetMenu(menuName = "Items/Item Data")]
public class ItemDataSO : ScriptableObject
{
    public string itemName;
    //public Sprite icon;
    public GameObject worldPrefab;
}
