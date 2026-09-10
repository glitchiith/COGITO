using UnityEngine;

[System.Serializable]
public class HotbarSlot
{
    public Buff temporaryBuff;
    public Consumable consumable;
    public int consumableQuantity;
    public ThrowableData throwable;
    public int throwableQuantity;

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

    public bool ContainsThrowable()
    {
        return throwable != null && throwableQuantity > 0;
    }

    public bool IsEmpty()
    {
        return temporaryBuff == null && 
            (consumable == null || consumableQuantity <= 0) &&
            (throwable == null || throwableQuantity <= 0);
    }

    public void Clear()
    {
        temporaryBuff = null;
        consumable = null;
        consumableQuantity = 0;
        throwable = null;
        throwableQuantity = 0;
    }
}