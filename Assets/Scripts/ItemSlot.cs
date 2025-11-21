using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] public Image itemImage;
    [SerializeField] public TMP_Text itemQuantityText;

    public string itemName;
    public string itemDescription;
    public int quantity;
    public Sprite itemSprite;

    [SerializeField] public GameObject selectedpanel;
    private bool isSelected;

    private InventoryManager inventoryManager;

    public void SetInventoryManager(InventoryManager manager)
    {
        inventoryManager = manager;
    }

    public void AddItem(string newItemName, int newQuantity, Sprite newItemSprite, string newDescription)
    {
        if (itemName == newItemName)
        {
            quantity += newQuantity;
        }
        else
        {
            itemName = newItemName;
            quantity = newQuantity;
            itemSprite = newItemSprite;
            itemDescription = newDescription;
        }
        UpdateUI();
    }

    public void UpdateUI()
    {
        itemQuantityText.text = quantity.ToString();
        itemImage.enabled = true;
        itemImage.sprite = itemSprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        }
    }

    private void OnLeftClick()
    {
        if (!isSelected)
        {
            inventoryManager.ClearSelection();
            selectedpanel.SetActive(true);
            isSelected = true;
            inventoryManager.ShowItemDescription(itemName, itemDescription);
        }
        else
        {
            selectedpanel.SetActive(false);
            isSelected = false;
            inventoryManager.ShowItemDescription("", "");
        }

        Debug.Log($"Left Clicked on {itemName}");
    }

    private void OnRightClick()
    {
        Debug.Log($"Right Clicked on {itemName}");
    }

    public void Deselect()
    {
        selectedpanel.SetActive(false);
        isSelected = false;
    }
}
