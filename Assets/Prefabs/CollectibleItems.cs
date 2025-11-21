using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite itemIcon;
    [SerializeField, TextArea(2, 5)] private string itemDescription;
    [SerializeField] private int quantity = 1;

    private InventoryManager inventoryManager;

    void Start()
    {
        inventoryManager = FindAnyObjectByType<InventoryManager>();

        if (inventoryManager == null)
            Debug.LogError("InventoryManager not found in scene!");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (inventoryManager != null)
        {
            inventoryManager.AddItem(itemName, quantity, itemIcon, itemDescription);
        }
        else
        {
            Debug.LogError("Cannot add item: InventoryManager is NULL!");
        }

        // Notify level manager
        if (LevelManager.Instance != null)
            LevelManager.Instance.OnItemCollected();

        Destroy(gameObject);
    }
}
