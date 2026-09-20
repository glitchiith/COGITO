namespace Nikil.Chakradhari
{
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    List<Skill> skills;
    public void ApplySkills(PlayerScript ps)
    {
        foreach (Skill skill in skills)
        {
            skill.ApplySkill(ps);
        }
    }
    public void AddSkill(Skill s)
    {
        skills.Append(s);
    }
}
}
