using UnityEngine;

public class InteractableItem : MonoBehaviour
{

    public ScriptableItem item;
    public SpriteRenderer spriteRenderer;
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        spriteRenderer.sprite = item.itemSprite;
        
    }

}
