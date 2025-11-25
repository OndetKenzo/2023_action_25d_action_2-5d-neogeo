using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassInfoVolume : MonoBehaviour
{
    private static PassInfoVolume instance;
    public float relativeVolumeMusic;
    public float relativeVolumeSFX;

    public static PassInfoVolume Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("No instance of PassInfo");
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
        relativeVolumeMusic = 0.5f;
        relativeVolumeSFX = 1;
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeVolumeMusic(float value)
    {
        relativeVolumeMusic = value;
        GameObject[] allAudioSources = GameObject.FindGameObjectsWithTag("AudioSourceMusic");

        foreach (GameObject source in allAudioSources)
        {
            source.GetComponent<AudioSource>().volume = relativeVolumeMusic;
        }
    }

    public void ChangeVolumeSFX(float value)
    {
        relativeVolumeSFX = value;
        GameObject[] allAudioSources = GameObject.FindGameObjectsWithTag("AudioSourceSFX");

        foreach (GameObject source in allAudioSources)
        {
            source.GetComponent<AudioSource>().volume = relativeVolumeSFX;
        }
    }
}
