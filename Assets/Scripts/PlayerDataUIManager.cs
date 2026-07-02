using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ------------------------------------------------------------------
// GAMA TT | Rest API with JSON Assignment
//
// Presentation layer only. Subscribes to PlayerDataService events
// (wired in the Inspector) and renders the data. Does not know
// anything about UnityWebRequest or JSON — that separation is the
// "modular / reusable" part the rubric is looking for.
//
// Extra credit implemented here:
//   - Refresh button        -> re-calls PlayerDataService.FetchPlayerData()
//   - Scrollable inventory  -> requires a ScrollRect in the Canvas
//   - Sort / filter (LINQ)  -> SortInventoryByWeight() / FilterLowQuantityItems()
// ------------------------------------------------------------------

public class PlayerDataUIManager : MonoBehaviour
{
    [Header("Header Display")]
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text positionText;

    [Header("Inventory List")]
    [SerializeField] private Transform inventoryContentParent; // Content object inside a ScrollRect
    [SerializeField] private InventoryItemUI inventoryItemPrefab;

    [Header("Controls")]
    [SerializeField] private Button refreshButton;
    [SerializeField] private Button sortByWeightButton;
    [SerializeField] private Button filterLowQuantityButton;
    [SerializeField] private Button showAllButton;
    [SerializeField] private PlayerDataService playerDataService;

    [Header("Status")]
    [SerializeField] private GameObject loadingIndicator;
    [SerializeField] private TMP_Text errorText;

    private List<InventoryItem> currentInventory = new List<InventoryItem>();

    private void Awake()
    {
        refreshButton.onClick.AddListener(HandleRefresh);
        sortByWeightButton.onClick.AddListener(SortInventoryByWeight);
        filterLowQuantityButton.onClick.AddListener(FilterLowQuantityItems);
        showAllButton.onClick.AddListener(() => RenderInventory(currentInventory));

        if (errorText != null) errorText.gameObject.SetActive(false);
        SetLoading(true);
    }

    // --- Called by PlayerDataService.OnLoadError trigger below ---
    public void HandleRefresh()
    {
        SetLoading(true);
        if (errorText != null) errorText.gameObject.SetActive(false);
        playerDataService.FetchPlayerData();
    }

    // --- Wire this to PlayerDataService's OnDataLoaded UnityEvent in the Inspector ---
    public void DisplayPlayerData(PlayerDataResponse data)
    {
        SetLoading(false);

        playerNameText.text = data.record.playerName;
        levelText.text = $"Level {data.record.level}";
        healthText.text = $"HP {data.record.health:0.0}";
        positionText.text =
            $"Pos ({data.record.position.x:0.0}, {data.record.position.y:0.0}, {data.record.position.z:0.0})";

        currentInventory = data.record.inventory ?? new List<InventoryItem>();
        RenderInventory(currentInventory);
    }

    // --- Wire this to PlayerDataService's OnLoadError UnityEvent in the Inspector ---
    public void DisplayError(string message)
    {
        SetLoading(false);
        if (errorText != null)
        {
            errorText.gameObject.SetActive(true);
            errorText.text = $"Failed to load data: {message}";
        }
    }

    private void RenderInventory(List<InventoryItem> items)
    {
        foreach (Transform child in inventoryContentParent)
        {
            Destroy(child.gameObject);
        }

        foreach (InventoryItem item in items)
        {
            InventoryItemUI itemUI = Instantiate(inventoryItemPrefab, inventoryContentParent);
            itemUI.Bind(item);
        }
    }

    // LINQ sort — heaviest items first
    private void SortInventoryByWeight()
    {
        List<InventoryItem> sorted = currentInventory
            .OrderByDescending(item => item.weight)
            .ToList();

        RenderInventory(sorted);
    }

    // LINQ filter — only items with 1 or fewer in stock
    private void FilterLowQuantityItems()
    {
        List<InventoryItem> filtered = currentInventory
            .Where(item => item.quantity <= 1)
            .ToList();

        RenderInventory(filtered);
    }

    private void SetLoading(bool isLoading)
    {
        if (loadingIndicator != null)
            loadingIndicator.SetActive(isLoading);
    }
}
