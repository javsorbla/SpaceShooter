using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MusicParameter = "MusicVolume";
    private const string SfxParameter = "SfxVolume";
    private const float MinVolume = 0.0001f;

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private float minTimeBetweenSameClip = 0.05f;

    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    private readonly Dictionary<AudioClip, float> lastPlayTimes = new Dictionary<AudioClip, float>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = PlayerPrefs.GetFloat(MusicParameter, 1f);
        SfxVolume = PlayerPrefs.GetFloat(SfxParameter, 1f);
    }

    private void Start()
    {
        if (Instance != this) return;

        ApplyVolume(MusicParameter, MusicVolume);
        ApplyVolume(SfxParameter, SfxVolume);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip == null) return;

        float now = Time.unscaledTime;

        if (lastPlayTimes.TryGetValue(clip, out float lastTime) && now - lastTime < minTimeBetweenSameClip)
        {
            return;
        }

        lastPlayTimes[clip] = now;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayButtonClick()
    {
        PlaySfx(buttonClickClip);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = value;
        ApplyVolume(MusicParameter, value);
        PlayerPrefs.SetFloat(MusicParameter, value);
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = value;
        ApplyVolume(SfxParameter, value);
        PlayerPrefs.SetFloat(SfxParameter, value);
    }

    private void ApplyVolume(string parameter, float value)
    {
        mixer.SetFloat(parameter, Mathf.Log10(Mathf.Max(value, MinVolume)) * 20f);
    }
}