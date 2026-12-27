using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("BGM")]
    [SerializeField] private AudioSource _bgmSource;

    [Header("SE")]
    [SerializeField] private AudioSource _seSource;

    [Header("BGM‰¹—Ê")]
    [Range(0f, 1f)]
    [SerializeField] private float _bgmVolume = 0.5f;

    [Header("SE‰¹—Ê")]
    [Range(0f, 1f)]
    [SerializeField] private float _seVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_bgmSource != null)
        {
            _bgmSource.volume = _bgmVolume;
        }

        if (_seSource != null)
        {
            _seSource.volume = _seVolume;
        }
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (_bgmSource == null || clip == null) return;

        if (_bgmSource.clip == clip && _bgmSource.isPlaying) return;

        _bgmSource.clip = clip;
        _bgmSource.loop = loop;
        _bgmSource.volume = _bgmVolume;
        _bgmSource.Play();
    }

    public void StopBGM()
    {
        if (_bgmSource == null) return;
        _bgmSource.Stop();
    }

    public void PlaySE(AudioClip clip)
    {
        if (_seSource == null || clip == null) return;

        _seSource.PlayOneShot(clip, _seVolume);
    }

    public void SetBGMVolume(float volume)
    {
        _bgmVolume = Mathf.Clamp01(volume);

        if (_bgmSource != null)
        {
            _bgmSource.volume = _bgmVolume;
        }
    }

    public void SetSEVolume(float volume)
    {
        _seVolume = Mathf.Clamp01(volume);

        if (_seSource != null)
        {
            _seSource.volume = _seVolume;
        }
    }
}