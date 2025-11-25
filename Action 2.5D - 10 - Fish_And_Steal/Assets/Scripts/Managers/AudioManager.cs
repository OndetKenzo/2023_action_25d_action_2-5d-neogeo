using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    public AudioSource[] musicSources;
    public AudioSource SFXSource;

    public AudioClip[] sfx;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("No instance of AudioManager");
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        foreach (AudioSource source in musicSources)
        {
            if (source.name == "PauseMusicSource")
            {
                source.Play();
                source.Pause();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.clip = clip;
        SFXSource.PlayOneShot(clip);
    }
    
    public void PausedMusic(bool paused)
    {
        if (paused)
        {
            foreach (AudioSource source in musicSources)
            {
                if (source.name == "PauseMusicSource")
                {
                    source.UnPause();
                }
                else
                {
                    source.Pause();
                }
            }
        }
        else
        {
            foreach (AudioSource source in musicSources)
            {
                if (source.name == "PauseMusicSource")
                {
                    source.Pause();
                }
                else
                {
                    source.UnPause();
                }
            }
        }
    }

    public void SwitchMusic()
    {
        foreach (AudioSource source in musicSources)
        {
            if (source.name == "PlayerMusicSource" || source.name == "FishMusicSource")
            {
                
                source.mute = !source.mute;
            }
        }
    }
}
