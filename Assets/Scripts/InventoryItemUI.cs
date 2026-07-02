using UnityEngine;
using TMPro;

// ------------------------------------------------------------------
// GAMA TT | Rest API with JSON Assignment
// A single row in the scrollable inventory list.
// Attach this to your inventory item prefab.
// ------------------------------------------------------------------

public class InventoryItemUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text weightText;

    public void Bind(InventoryItem item)
    {
        itemNameText.text = item.itemName;
        quantityText.text = $"x{item.quantity}";
        weightText.text = $"{item.weight:0.0} kg";
    }
}
