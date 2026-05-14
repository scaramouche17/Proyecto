using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip footstepClip;
    public float stepInterval = 0.5f;
    private float stepTimer;

    public void PlayFootsteps(float horizontal, float vertical)
    {
        // Solo suena si nos estamos moviendo
        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0)
            {
                audioSource.PlayOneShot(footstepClip);
                stepTimer = stepInterval;
            }
        }
    }
}