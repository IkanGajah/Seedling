using System;
using UnityEngine;

public class GamePauseUI : MonoBehaviour
{
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnpaused;
    [SerializeField] private Transform pauseMenu;

    private void Start()
    {
        Hide();

    }

    public void Show()
    {
        pauseMenu.gameObject.SetActive(true);
        OnGamePaused?.Invoke(this, EventArgs.Empty);
    }
    public void Hide()
    {
        pauseMenu.gameObject.SetActive(false);
        OnGameUnpaused?.Invoke(this, EventArgs.Empty);
    }
}
