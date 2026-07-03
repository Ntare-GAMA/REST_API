# Rest API with JSON ; Unity Player Data Viewer

A Unity application that fetches player data from a remote JSON API,
deserializes it into C# objects, and displays it through a structured,
interactive UI.

## Overview

The app connects to a REST endpoint at runtime, pulls down JSON describing
a player's stats and inventory, and renders it inside Unity's UI system.
Data can be refreshed on demand, and the inventory list supports sorting
and filtering.

**API Source:** `[https://api.jsonbin.io/v3/b/6686a992e41b4d34e40d06fa]([url](https://api.jsonbin.io/v3/b/6686a992e41b4d34e40d06fa))`

## Features

- Runtime API fetch via `UnityWebRequest`
- JSON deserialization into strongly-typed C# classes
- Header display of player name, level, health, and position
- Scrollable inventory list (item name, quantity, weight per row)
- Refresh button — re-fetches data on demand
- Sort by Weight — reorders inventory using LINQ
- Filter Low Stock — shows only items with quantity ≤ 1, using LINQ
- Show All — resets the list to its full, unfiltered state
- Error handling with on-screen feedback if the request fails

## Project Structure

```
Assets/Scripts/
├── Models/
│   └── PlayerDataModels.cs      # C# classes matching the JSON structure
├── Services/
│   └── PlayerDataService.cs     # Handles the API call and deserialization
└── UI/
    ├── PlayerDataUIManager.cs   # Displays data, handles button interactions
    └── InventoryItemUI.cs       # Single inventory row component
```

## Architecture

The code is split into three layers with clear responsibilities:

- **`PlayerDataService`** — solely responsible for calling the API and
  deserializing the response. Broadcasts results via `UnityEvent`s so it
  has no knowledge of how the data is displayed.
- **`PlayerDataUIManager`** — solely responsible for displaying data and
  handling UI interactions. Has no knowledge of `UnityWebRequest` or JSON.
- **`InventoryItemUI`** — a small, reusable component representing a
  single inventory row.

This separation means the fetch logic and the display logic can be
modified or reused independently of one another.

## JSON Structure

The API returns a bin with two top-level objects: `record` (the actual
player data) and `metadata` (the bin's own info — id, privacy, timestamp).

`record` contains a player name, level, and health as flat fields, a
nested `position` object (x/y/z), and an `inventory` array of objects
(item name, quantity, weight). This was modeled with a `[Serializable]`
C# class per JSON object — `PlayerDataResponse` → `PlayerRecord` →
`Position` / `List<InventoryItem>` — so `JsonUtility.FromJson<PlayerDataResponse>()`
deserializes the whole response in a single call.

One detail worth noting: the JSON key `private` collides with a C#
reserved word, so `BinMetadata` uses `@private`, which still matches the
JSON key correctly.

## UI Design

The screen is split into three zones. A header panel displays the
player's core stats — name, level, health, and position — stacked
vertically in order of importance. A control panel holds four buttons
(Refresh, Sort by Weight, Filter Low Stock, Show All), each color-coded
so their functions are easy to distinguish at a glance. A scrollable
panel lists the player's inventory, with each row broken into three
aligned columns — item name, quantity, and weight.

## Setup

1. Open the project in Unity 6 (6000.4.5f1 or later recommended)
2. Ensure TextMeshPro Essentials are imported (`Window > TextMeshPro > Import TMP Essential Resources`)
3. Open the main scene
4. Press Play — the app fetches data automatically on start

## Challenges

The main issue encountered was a `NullReferenceException` thrown from
`InventoryItemUI.Bind()` on the first render. The cause was that the
inventory row prefab's text references had not been assigned in the
Inspector before the prefab was saved — the script compiled correctly,
but broke at runtime. This was resolved by reopening the prefab and
assigning the missing references.

A second issue was layout-related: newly created UI elements in Unity
default to the same position, so the header, buttons, and inventory rows
initially rendered stacked directly on top of one another, making
buttons unclickable and text unreadable. This was resolved by adding
Vertical and Horizontal Layout Groups to the relevant parent objects,
along with Layout Element components to give rows and columns fixed
preferred sizes. A related issue was a background panel intercepting
clicks meant for buttons beneath it, solved by disabling its Raycast
Target and reordering it to the back of the hierarchy.

## Extra Credit Implemented

- Refresh button, re-triggering the same fetch pipeline
- Scrollable inventory list via `ScrollRect`
- LINQ-based sorting (by weight, descending) and filtering (low stock)

## Author

NTARE GAMA Allan — African Leadership University
