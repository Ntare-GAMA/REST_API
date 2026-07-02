# Setup Guide — Rest API with JSON (GAMA TT)

This covers everything to do **inside the Unity Editor** after importing the scripts.
The scripts do nothing until GameObjects and UI elements are wired to them.

## 1. Import the scripts

Copy the `Scripts/` folder into your Unity project's `Assets/` folder
(e.g. `Assets/Scripts/`). Unity will compile automatically.

## 2. Create the API Manager object

1. In your scene, create an empty GameObject: **`APIManager`**
2. Add the `PlayerDataService` component to it
3. Leave the API URL as-is (already points to your bin)

## 3. Build the Canvas hierarchy

Create a Canvas (`GameObject > UI > Canvas`) with this structure:

```
Canvas
├── HeaderPanel
│   ├── PlayerNameText (TMP)
│   ├── LevelText (TMP)
│   ├── HealthText (TMP)
│   └── PositionText (TMP)
├── ControlsPanel
│   ├── RefreshButton
│   ├── SortByWeightButton
│   ├── FilterLowQuantityButton
│   └── ShowAllButton
├── InventoryScrollView (Scroll Rect)
│   └── Viewport
│       └── Content   <-- Vertical Layout Group + Content Size Fitter
├── LoadingIndicator (any spinner/text — active by default)
└── ErrorText (TMP — inactive by default)
```

**Recommended setup for `Content`:**
- Add a **Vertical Layout Group** (spacing ~8, child alignment: upper center)
- Add a **Content Size Fitter** (Vertical Fit: Preferred Size)
- This makes the scroll list grow automatically as items are added

## 4. Build the inventory item prefab

1. Create a UI element (e.g. a horizontal panel) with 3 TMP Text children:
   `ItemName`, `Quantity`, `Weight`
2. Add the `InventoryItemUI` script to the root of this prefab
3. Drag the 3 text fields into the script's Inspector slots
4. Drag this GameObject into your `Assets/Prefabs/` folder to make it a prefab,
   then delete it from the scene

## 5. Set up the UI Manager

1. Create an empty GameObject: **`UIManager`**
2. Add the `PlayerDataUIManager` component
3. In the Inspector, drag in every reference:
   - Header texts → the 4 TMP fields
   - Inventory Content Parent → the `Content` object from step 3
   - Inventory Item Prefab → the prefab from step 4
   - Buttons → the 4 buttons from `ControlsPanel`
   - Player Data Service → the `APIManager` GameObject
   - Loading Indicator / Error Text → the objects from step 3

## 6. Connect the events (the important part)

On the `APIManager` GameObject, in the `PlayerDataService` component:

- **On Data Loaded ()** → drag in `UIManager` → select
  `PlayerDataUIManager.DisplayPlayerData`
- **On Load Error (String)** → drag in `UIManager` → select
  `PlayerDataUIManager.DisplayError`

This is what connects your fetch logic to your display logic without
either script needing a direct reference to the other's internals.

## 7. Press Play

On `Start()`, `PlayerDataService` automatically fetches the data. You should see:

- **BSE Maestro**, Level 10, HP 85.5, Pos (1.0, 2.0, 3.0)
- 3 inventory rows: Sword, Shield, Potion
- Refresh re-fetches; Sort/Filter re-render the same list using LINQ

## Troubleshooting

- **Nothing appears / errors in Console** → check every Inspector slot is filled;
  a null reference here is almost always a missing drag-and-drop.
- **"Cannot connect"** → check internet connection; check the URL has no
  trailing spaces.
- **Inventory list doesn't scroll** → confirm `Content` has both a
  Vertical Layout Group and Content Size Fitter, and the ScrollRect's
  `Content` field points to it.
