using UnityEngine;

[CreateAssetMenu(fileName = "PlayerAttacks", menuName = "Scriptable Objects/PlayerAttacks")]
public class PlayerAttack : ScriptableObject
{
    public string attackName;
    public float damageModifier;
    public float stallTime;
    public string animTriggerName;
}
