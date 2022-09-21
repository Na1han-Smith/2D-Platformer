using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("Audio & SFX")]
    public AudioSource audioSourceSFX;
    public AudioClip jumpSFX;
    public AudioClip runSFX;
    public void PlayJumpSFX()
    {
        audioSourceSFX.clip = jumpSFX;
        audioSourceSFX.Play();
    }

    public void PlayRunSFX()
    {
        audioSourceSFX.clip = runSFX;
        audioSourceSFX.Play();
    }
}
