using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSingleton : MonoBehaviour
{
    public AudioSource audioSourceSFX;
    public AudioClip jumpSFX;
    public AudioClip runSFX;
    public AudioClip hurtSFX;
    public AudioClip activateSFX;

    private static AudioSingleton _instance = null;

    private void Awake() 
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(_instance);
        }
    }
    public static AudioSingleton Instance
    {
        get { return _instance; }
    }

    public void Jump()
    {
        audioSourceSFX.clip = jumpSFX;
        audioSourceSFX.Play();
    }
    public void Run()
    {
        audioSourceSFX.clip = runSFX;
        audioSourceSFX.Play();
    }
    public void Activate()
    {
        audioSourceSFX.clip = activateSFX;
        audioSourceSFX.Play();
    }
    public void Hurt()
    {
        audioSourceSFX.clip = hurtSFX;
        audioSourceSFX.Play();
    }
}

