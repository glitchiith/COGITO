using UnityEngine;

public abstract class Skill
{
    public virtual void ApplySkill(PlayerScript ps)
    {
        Debug.Log("Skill here");
    }
}
