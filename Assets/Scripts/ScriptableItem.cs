using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "ScriptableObjectsItem")]

public class ScriptableItem : ScriptableObject
{

    public string itemName;
    public string itemDescription;
    public int itemSellPrice;
    public Sprite itemSprite;

    

}
