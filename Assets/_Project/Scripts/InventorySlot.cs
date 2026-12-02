using System;

[System.Serializable]
public struct InventorySlot
{
    public CollectibleItemData itemData;
    public int itemCount;

    public InventorySlot(CollectibleItemData data, int count)
    {
        itemData = data;
        itemCount = count;
    }

    public bool isEmpty => itemData == null || itemCount <= 0;
}