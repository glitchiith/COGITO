using UnityEngine;
using System;
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public Sound[] SFX, BGM;
    public AudioSource SFXSource, BGMSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        PlayBGM("MainMenu");
        SetMusicVolume(0.25f);
        SetSFXVolume(0.25f);
    }
    public void PlaySFX(string name)
    {
        Sound s = Array.Find(SFX, x => x.name == name);
        if (s == null)
        {
            Debug.LogWarning($"SFX '{name}' was not found!");
            return;
        }
        SFXSource.PlayOneShot(s.clip);
    }
    public void PlayBGM(string name)
    {
        Sound s = Array.Find(BGM, x => x.name == name);
        if (s == null)
        {
            Debug.LogWarning($"BGM '{name}' was not found!");
            return;
        }
        BGMSource.clip = s.clip;
        BGMSource.Play();
    }
    public void SetMusicVolume(float volume)
    {
        BGMSource.volume = volume;
    }
    public void SetSFXVolume(float volume)
    {
        SFXSource.volume = volume;
    }
}
