using UnityEngine;

public class InventoryManager : MonoBehaviour
{

    public static InventoryManager Instance;

    void Awake()
    {
        if(Instance != this && Instance != null)
        {
            Destroy(GameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public ScriptableItem[] items;
    public Text[] itemsMenu;
    public Image[] itemsImages;

    public void AddItem(ScriptableItem item)
    {
        for(int i = 0; i < item.Lenght; i++)
        {
            if(items [i] == null)
            {
                items[i] = item;
                itemsNames[i] = text = item.itemName;
                itemImages[i] = sprite = item.itemSprite;


            }
        }
    }

}
