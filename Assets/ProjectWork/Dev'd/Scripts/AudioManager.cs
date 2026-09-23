using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public Sound[] SFX, BGM;
    public AudioSource SFXSource, BGMSource;

    [Header("3D SFX Settings")]
    public float minDistance = 3f;
    public float maxDistance = 50f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        PlayBGM("MainMenu");
        SetMusicVolume(0.25f);
        SetSFXVolume(0.25f);
    }

    public void PlaySFX(string name, float volumeScale = 1f)
    {
        Sound sound = FindSound(SFX, name, "SFX");
        if (sound == null)
            return;

        SFXSource.PlayOneShot(sound.clip, volumeScale);
    }

    public void PlaySFXAtPosition(string name, Vector3 position, float volumeScale = 1f)
    {
        Sound sound = FindSound(SFX, name, "SFX");
        if (sound == null)
            return;

        AudioSource.PlayClipAtPoint(
            sound.clip,
            position,
            SFXSource.volume * volumeScale);
    }

    public AudioSource PlaySFXLoop(string name, Transform followTarget, float volumeScale = 1f)
    {
        Sound sound = FindSound(SFX, name, "SFX");
        if (sound == null || followTarget == null)
            return null;

        GameObject emitter = new GameObject($"Looping SFX - {name}");
        emitter.transform.SetParent(followTarget, false);

        AudioSource loopSource = emitter.AddComponent<AudioSource>();
        loopSource.clip = sound.clip;
        loopSource.loop = true;
        loopSource.playOnAwake = false;
        loopSource.spatialBlend = 1f;
        loopSource.minDistance = minDistance;
        loopSource.maxDistance = maxDistance;
        loopSource.dopplerLevel = 0f;
        loopSource.volume = SFXSource.volume * volumeScale;
        loopSource.Play();

        return loopSource;
    }

    public void StopSFXLoop(AudioSource loopSource)
    {
        if (loopSource == null)
            return;

        loopSource.Stop();
        Destroy(loopSource.gameObject);
    }

    public void PlayBGM(string name)
    {
        Sound sound = FindSound(BGM, name, "BGM");
        if (sound == null)
            return;

        BGMSource.clip = sound.clip;
        BGMSource.loop = true;
        BGMSource.Play();
    }

    public void SetMusicVolume(float volume)
    {
        BGMSource.volume = Mathf.Clamp01(volume);
    }

    public void SetSFXVolume(float volume)
    {
        SFXSource.volume = Mathf.Clamp01(volume);
    }

    private Sound FindSound(Sound[] sounds, string name, string category)
    {
        Sound sound = Array.Find(sounds, x => x != null && x.name == name);

        if (sound == null || sound.clip == null)
        {
            Debug.LogWarning($"{category} '{name}' was not found or has no AudioClip!");
            return null;
        }

        return sound;
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
}
