using UnityEngine;

[System.Serializable]
public class HotbarSlot
{
    public Buff temporaryBuff;
    public Consumable consumable;
    public int consumableQuantity;

    public bool IsEmpty()
    {
        return temporaryBuff == null && 
               (consumable == null || consumableQuantity <= 0);
    }

    public bool ContainsTemporaryBuff()
    {
        return temporaryBuff != null;
    }

    public bool ContainsConsumable()
    {
        return temporaryBuff == null && 
               consumable != null && 
               consumableQuantity > 0;
    }

    public void Clear()
    {
        temporaryBuff = null;
        consumable = null;
        consumableQuantity = 0;
    }
}