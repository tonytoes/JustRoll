using UnityEngine;
using UnityEngine.VFX;  
public class EffectTrigger : MonoBehaviour
{
    public VisualEffect vfx;
    public AudioSource audioSource;

    void Start()
    {
        if (vfx != null)
        {
            vfx.Play();
        }

        if (audioSource != null)
        {
            audioSource.loop = true; // keep looping
            audioSource.Play();
        }
    }

    void OnDisable()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
