using System;
using UnityEngine;

public class GamePauseUI : MonoBehaviour
{
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnpaused;
    [SerializeField] private Transform pauseMenu;
    private bool isShowed = false;

    private void Start()
    {
        pauseMenu.gameObject.SetActive(false);
        isShowed = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isShowed)
                Hide();
            else
                Show();
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMenyiram();
            }
        }

        if (GameManager.Instance.IsGameOver()) return;
    }

    public void Show()
    {
        if (isShowed) return;
        isShowed = true;
        pauseMenu.gameObject.SetActive(true);
        OnGamePaused?.Invoke(this, EventArgs.Empty);
    }

    public void Hide()
    {
        if (!isShowed) return;
        isShowed = false;
        pauseMenu.gameObject.SetActive(false);
        OnGameUnpaused?.Invoke(this, EventArgs.Empty);
    }
}
