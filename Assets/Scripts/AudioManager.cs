using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Komponen Pemutar")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Musik Latar (BGM)")]
    [SerializeField] private AudioClip bgmSceneIni;

    [Header("Daftar Efek Suara (SFX)")]
    [SerializeField] private AudioClip sfxKlikTombol;
    [SerializeField] private AudioClip sfxMenyiram;
    [SerializeField] private AudioClip sfxMemukulSerangga;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Otomatis memutar musik latar sesuai scene yang sedang dibuka
        if (bgmSource != null && bgmSceneIni != null)
        {
            bgmSource.clip = bgmSceneIni;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // Dipanggil lewat OnClick pada semua tombol UI (Menu, Settings, Pilih Alat)
    public void PlayKlik()
    {
        if (sfxSource != null && sfxKlikTombol != null)
        {
            sfxSource.PlayOneShot(sfxKlikTombol);
        }
    }

    // Dipanggil otomatis saat tanaman disiram
    public void PlayMenyiram()
    {
        if (sfxSource != null && sfxMenyiram != null)
        {
            sfxSource.PlayOneShot(sfxMenyiram);
        }
    }

    // Dipanggil otomatis saat serangga dipukul
    public void PlayMemukul()
    {
        if (sfxSource != null && sfxMemukulSerangga != null)
        {
            sfxSource.PlayOneShot(sfxMemukulSerangga);
        }
    }
}