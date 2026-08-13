using UnityEngine;

[System.Serializable]
public class HotbarSlot
{
    public Buff temporaryBuff;

    // TODO: Replace this with a Consumable reference
    // once the consumable system is implemented.
    public int consumableQuantity;

    public bool IsEmpty()
    {
        return temporaryBuff == null && consumableQuantity <= 0;
    }

    public bool ContainsTemporaryBuff()
    {
        return temporaryBuff != null;
    }

    public bool ContainsConsumable()
    {
        return temporaryBuff == null && consumableQuantity > 0;
    }

    public void Clear()
    {
        temporaryBuff = null;
        consumableQuantity = 0;
    }
}