using UnityEngine;

[CreateAssetMenu(
    fileName = "New Throwable",
    menuName = "Inventory/Throwable"
)]
public class ThrowableData : ScriptableObject
{
    public string ThrowableName;
    public Sprite Icon;
    public GameObject Prefab;
    public float InitialVelocity = 15f;
    public int Quantity = 1;
    public float GravityMultiplier = 1f;
    public float MaxRange = 20f;               // max distance
    public bool IsArcThrow = true;             // true = grenade, false = dagger
    public int Cost = 40;       
    public int ShopQuantity = 5;    
    public Vector3 RotationOffset;
}