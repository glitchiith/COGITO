using UnityEngine;

public class PlayerAnimScript : MonoBehaviour
{
    public PlayerScript ps;
    public void PlaySound()
    {
        ps.PlayFootstep();
    }
}
