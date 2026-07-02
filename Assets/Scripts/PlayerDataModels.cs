using System;
using System.Collections.Generic;

// ------------------------------------------------------------------
// GAMA TT | Rest API with JSON Assignment
// Models matching the structure returned by:
// https://api.jsonbin.io/v3/b/6686a992e41b4d34e40d06fa
//
// Field names must match the JSON keys EXACTLY (case-sensitive)
// for JsonUtility to deserialize them correctly.
// ------------------------------------------------------------------

[Serializable]
public class Position
{
    public float x;
    public float y;
    public float z;
}

[Serializable]
public class InventoryItem
{
    public string itemName;
    public int quantity;
    public float weight;
}

[Serializable]
public class PlayerRecord
{
    public string playerName;
    public int level;
    public float health;
    public Position position;
    public List<InventoryItem> inventory;
}

[Serializable]
public class BinMetadata
{
    public string id;

    // "private" is a reserved C# keyword.
    // Prefixing with @ lets us use it as a field name while
    // JsonUtility still matches it against the JSON key "private".
    public bool @private;

    public string createdAt;
    public string name;
}

// Root object — mirrors the top-level { "record": {...}, "metadata": {...} }
[Serializable]
public class PlayerDataResponse
{
    public PlayerRecord record;
    public BinMetadata metadata;
}
