using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Transform settings;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TextMeshProUGUI sfxVolumeText;
    [SerializeField] private TextMeshProUGUI musicVolumeText;

    private void Start()
    {
        Hide();
        
        if (AudioManager.Instance != null)
        {
            bgmSlider.SetValueWithoutNotify(AudioManager.Instance.BgmVolume);
            sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayKlik();
            }
            Hide();
        }

        sfxVolumeText.text = AudioManager.Instance.GetVolumeSFX().ToString();
        musicVolumeText.text = AudioManager.Instance.GetVolumeMusic().ToString();
    }

    public void Show()
    {
        settings.gameObject.SetActive(true);
    }
    public void Hide()
    {
        settings.gameObject.SetActive(false);
    }
}
