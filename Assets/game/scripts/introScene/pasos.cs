using UnityEngine;

public class FootstepReceiver : MonoBehaviour
{
    public AudioSource footstepSource;
    public AudioClip footstepClip;

    // Este método será llamado desde el Animation Event
    public void OnFootstep()
    {
        if (footstepSource != null && footstepClip != null)
            footstepSource.PlayOneShot(footstepClip);
    }
}
