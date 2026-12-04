using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Transform settings;

    private void Start()
    {
        Hide();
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
