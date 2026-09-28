using UnityEngine;
using System;
using System.Collections;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public Sound[] SFX, BGM;
    public AudioSource SFXSource, BGMSource;
    private Coroutine musicTransition;
    private string targetTrackName;
    private float musicVolume = 0.25f;
    private float sceneMusicScale = 1f;
    public float MasterLevel { get; private set; } = 0.5f;
    public float MusicLevel { get; private set; } = 0.5f;
    public float SFXLevel { get; private set; } = 0.5f;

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
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        ApplyVolumeLevels();
        if (!BGMSource.isPlaying)
        {
            if (targetTrackName == "FloorCombat")
                PlayBGM("FloorCombat");
            else
                PlaySceneMusic(SceneManager.GetActiveScene().name);
        }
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

        if (targetTrackName == name && BGMSource.isPlaying && BGMSource.loop)
            return;

        StopMusicTransition();
        StartTrack(sound, true);
    }

    public void FadeOutBGM(float seconds)
    {
        StopMusicTransition();
        musicTransition = StartCoroutine(FadeOutMusic(Mathf.Max(0.01f, seconds)));
    }

    public void SetFloorCombat(bool inCombat)
    {
        string scene = SceneManager.GetActiveScene().name;
        if (scene != "RoomGen" && scene != "RoomGen_Floor2")
            return;

        string nextTrack = inCombat ? "FloorCombat" : "FloorCalm";
        if (targetTrackName == nextTrack)
            return;

        Sound sound = FindSound(BGM, nextTrack, "BGM");
        if (sound == null)
            return;

        StopMusicTransition();
        targetTrackName = nextTrack;
        musicTransition = StartCoroutine(FadeToTrack(sound, 0.5f));
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlaySceneMusic(scene.name);
    }

    private void PlaySceneMusic(string sceneName)
    {
        sceneMusicScale = sceneName == "ScoreSubmit" && LevelLoader.instance != null
            && !LevelLoader.instance.hasWon ? 0.45f : 1f;

        switch (sceneName)
        {
            case "MainMenu1": PlayBGM("MainMenu"); break;
            case "ScoreSubmit": PlayBGM("Credits"); break;
            case "RoomGen":
            case "RoomGen_Floor2": PlayBGM("FloorCalm"); break;
            case "Boss1": PlayBossSequence("Boss1Intro", "Boss1Loop"); break;
            case "Boss2Final": PlayBossSequence("Boss2Intro", "Boss2Loop"); break;
            default:
                StopMusicTransition();
                BGMSource.Stop();
                targetTrackName = null;
                break;
        }
    }

    private void PlayBossSequence(string introName, string loopName)
    {
        Sound intro = FindSound(BGM, introName, "BGM");
        Sound loop = FindSound(BGM, loopName, "BGM");
        if (intro == null || loop == null)
            return;

        StopMusicTransition();
        StartTrack(intro, false);
        musicTransition = StartCoroutine(PlayLoopAfterIntro(intro, loop));
    }

    private IEnumerator PlayLoopAfterIntro(Sound intro, Sound loop)
    {
        yield return new WaitForSecondsRealtime(intro.clip.length);
        if (BGMSource.clip == intro.clip)
            StartTrack(loop, true);
        musicTransition = null;
    }

    private IEnumerator FadeToTrack(Sound sound, float duration)
    {
        float startVolume = BGMSource.volume;
        for (float elapsed = 0f; elapsed < duration * 0.5f; elapsed += Time.unscaledDeltaTime)
        {
            BGMSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / (duration * 0.5f));
            yield return null;
        }

        StartTrack(sound, true);
        BGMSource.volume = 0f;
        float finalVolume = musicVolume * sceneMusicScale;
        for (float elapsed = 0f; elapsed < duration * 0.5f; elapsed += Time.unscaledDeltaTime)
        {
            BGMSource.volume = Mathf.Lerp(0f, finalVolume, elapsed / (duration * 0.5f));
            yield return null;
        }
        BGMSource.volume = finalVolume;
        musicTransition = null;
    }

    private IEnumerator FadeOutMusic(float duration)
    {
        float startVolume = BGMSource.volume;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            BGMSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }
        BGMSource.Stop();
        BGMSource.volume = 0f;
        targetTrackName = null;
        musicTransition = null;
    }

    private void StartTrack(Sound sound, bool loop)
    {
        BGMSource.Stop();
        BGMSource.clip = sound.clip;
        BGMSource.loop = loop;
        BGMSource.volume = musicVolume * sceneMusicScale;
        BGMSource.Play();
        targetTrackName = sound.name;
    }

    private void StopMusicTransition()
    {
        if (musicTransition == null)
            return;
        StopCoroutine(musicTransition);
        musicTransition = null;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        BGMSource.volume = musicVolume * sceneMusicScale;
    }

    public void SetSFXVolume(float volume)
    {
        SFXSource.volume = Mathf.Clamp01(volume);
    }

    public void SetMasterLevel(float level)
    {
        MasterLevel = Mathf.Clamp01(level);
        ApplyVolumeLevels();
    }

    public void SetMusicLevel(float level)
    {
        MusicLevel = Mathf.Clamp01(level);
        SetMusicVolume(MusicLevel * MasterLevel);
    }

    public void SetSFXLevel(float level)
    {
        SFXLevel = Mathf.Clamp01(level);
        SetSFXVolume(SFXLevel * MasterLevel);
    }

    private void ApplyVolumeLevels()
    {
        SetMusicVolume(MusicLevel * MasterLevel);
        SetSFXVolume(SFXLevel * MasterLevel);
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
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }
}
