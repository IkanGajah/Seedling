using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private const string BgmVolumeKey = "BgmVolume";
    private const string SfxVolumeKey = "SfxVolume";
    public float BgmVolume => bgmSource != null ? bgmSource.volume : 1f;
    public float SfxVolume => sfxSource != null ? sfxSource.volume : 1f;

    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip bgmSceneIni;

    [SerializeField] private AudioClip sfxMenang;
    [SerializeField] private AudioClip sfxKalah;
    [SerializeField] private AudioClip sfxKlikTombol;
    [SerializeField] private AudioClip sfxMenyiram;
    [SerializeField] private AudioClip sfxDipukulSerangga;
    [SerializeField] private AudioClip sfxMukul;

    private void Awake()
    {
        Instance = this;

        float bgmVolume = PlayerPrefs.GetFloat(BgmVolumeKey, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);

        if (bgmSource != null)
            bgmSource.volume = bgmVolume;

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    private void Start()
    {
        if (bgmSource != null && bgmSceneIni != null)
        {
            bgmSource.clip = bgmSceneIni;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    public void PlayKlik()
    {
        if (sfxSource != null && sfxKlikTombol != null)
        {
            sfxSource.PlayOneShot(sfxKlikTombol);
        }
    }

    public void PlayMenyiram()
    {
        if (sfxSource != null && sfxMenyiram != null)
        {
            sfxSource.PlayOneShot(sfxMenyiram);
        }
    }

    public void PlayDipukul()
    {
        if (sfxSource != null && sfxDipukulSerangga != null)
        {
            sfxSource.PlayOneShot(sfxDipukulSerangga);
        }
    }
    
    public void PlayMukul()
    {
        if (sfxSource != null && sfxMukul != null)
        {
            sfxSource.PlayOneShot(sfxMukul);
        }
    }
    
    public void PlayMenang()
    {
        if (sfxSource != null && sfxMenang != null)
        {
            sfxSource.PlayOneShot(sfxMenang);
        }
    }

    public void PlayKalah()
    {
        if (sfxSource != null && sfxKalah != null)
        {
            sfxSource.PlayOneShot(sfxKalah);
        }
    }

    public void VolumeChangeMusic(float value) 
    {
        bgmSource.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(BgmVolumeKey, value);
        PlayerPrefs.Save();
    }
    
    public void VolumeChangeSFX(float value) 
    { 
        sfxSource.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
        PlayerPrefs.Save();
    }

    public int GetVolumeSFX()
    {
        return (int)(sfxSource.volume * 100);
    }
    
    public int GetVolumeMusic()
    {
        return (int)(bgmSource.volume * 100);
    }
}