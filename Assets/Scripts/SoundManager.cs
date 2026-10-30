using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioSource hitSource;

    public static SoundManager instance;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if(hitSource.isPlaying)
        return;
    }

    public void SoundPlay()
    {
        hitSource.PlayOneShot(hitSound);
    }
}
