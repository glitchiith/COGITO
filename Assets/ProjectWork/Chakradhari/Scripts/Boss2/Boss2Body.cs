using UnityEngine;

public class Boss2Body : MonoBehaviour
{
    public void PlaySound()
    {
        AudioManager.instance.PlaySFXAtPosition(
            "Boss2 Slash",
            transform.position
        );
    }
}
