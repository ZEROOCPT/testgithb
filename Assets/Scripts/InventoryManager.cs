using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public InputAction OpenInventory;
    public GameObject InventoryMenu;
    private bool menuActivated;

    public GameObject itemSlotPrefab;
    public Transform inventorySlotsParent;

    [Header("Item Description UI")]
    public TMP_Text itemNameDetail;
    public TMP_Text itemDescDetail;

    private List<ItemSlot> itemSlots = new List<ItemSlot>();
    public static InventoryManager Instance;


    void Awake()
    {
        OpenInventory = new InputAction("OpenInventory", binding: "<Keyboard>/I");
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // ✅ inventori tidak hilang ketika refresh
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        OpenInventory.Enable();
        OpenInventory.performed += ToggleInventory;
    }

    void OnDisable()
    {
        OpenInventory.performed -= ToggleInventory;
        OpenInventory.Disable();
    }

    private void ToggleInventory(InputAction.CallbackContext context)
    {
        menuActivated = !menuActivated;
        InventoryMenu.SetActive(menuActivated);
        Time.timeScale = menuActivated ? 0f : 1f;
    }

    public void AddItem(string itemName, int quantity, Sprite itemSprite, string itemDescription)
    {
        foreach (var slot in itemSlots)
        {
            if (slot.itemName == itemName)
            {
                slot.AddItem(itemName, quantity, itemSprite, itemDescription);
                Debug.Log($"Added {quantity} of {itemName} to inventory.");
                return;
            }
        }

        GameObject newSlotObj = Instantiate(itemSlotPrefab, inventorySlotsParent);
        ItemSlot newSlot = newSlotObj.GetComponent<ItemSlot>();
        newSlot.AddItem(itemName, quantity, itemSprite, itemDescription);
        newSlot.SetInventoryManager(this);
        itemSlots.Add(newSlot);

        Debug.Log($"Created new slot and added {quantity} of {itemName} to inventory.");
    }

    public void ShowItemDescription(string name, string description)
    {
        itemNameDetail.text = name;
        itemDescDetail.text = description;
    }

    public void ClearSelection()
    {
        foreach (var slot in itemSlots)
        {
            slot.Deselect();
        }
    }
}
