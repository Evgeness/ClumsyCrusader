using System;
using Unity.VisualScripting;
using UnityEngine;

public class BoomArea : MonoBehaviour
{
    [SerializeField] private AudioClip boomSound;
    [SerializeField] private AudioSource boomSource;

    public void Boom()
    {
        Destroy(gameObject);
    }

    public void PlaySoundBoom()
    {
        if(boomSource.isPlaying)
        return;

        boomSource.PlayOneShot(boomSound);
    }
}
