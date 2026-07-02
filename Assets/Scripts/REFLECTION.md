# Reflection — Rest API with JSON

**Name:** GAMA
**Course:** Advanced C# Programming / Unity — ALU

## JSON Structure

The API (`https://api.jsonbin.io/v3/b/6686a992e41b4d34e40d06fa`) returns a bin
with two top-level objects: `record` (the actual player data) and `metadata`
(jsonbin.io's own info about the bin — id, privacy, timestamp).

`record` contains a player name, level, and health as flat fields, a nested
`position` object (x/y/z), and an `inventory` array of objects (item name,
quantity, weight). I modeled this with a `[Serializable]` C# class per JSON
object — `PlayerDataResponse` → `PlayerRecord` → `Position` /
`List<InventoryItem>` — so `JsonUtility.FromJson<PlayerDataResponse>()` could
deserialize the whole response in one call. One detail worth noting: the JSON
key `private` collides with a C# reserved word, so I used `@private` in
`BinMetadata`, which still matches the JSON key correctly.

## How the UI Presents the Data

[Fill in after you run it: describe your header layout, the scrollable
inventory list, and the visual style you used — e.g. dark background,
typography choices, etc.]

## Architecture

I split the code into three layers:
- **`PlayerDataService`** — only responsible for calling the API and
  deserializing the response; broadcasts results via `UnityEvent`s
- **`PlayerDataUIManager`** — only responsible for displaying data; has no
  knowledge of `UnityWebRequest` or JSON at all
- **`InventoryItemUI`** — a small reusable component per list row

This kept the data-fetching logic and the presentation logic fully decoupled,
so either could be changed or reused independently.

## Challenges & Extra Features

[Fill in after testing: any issues with UnityWebRequest timing, Canvas layout,
or the Inspector wiring. Extra credit implemented: refresh button, scrollable
inventory list via ScrollRect, and LINQ-based sort (by weight) and filter
(low quantity) buttons.]
