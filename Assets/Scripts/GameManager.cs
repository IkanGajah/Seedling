using System;
using System.Data.SqlTypes;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event EventHandler OnSpecialEnemySpawned;
    public event EventHandler OnStateChanged;
    [SerializeField] public GamePauseUI gamePauseUI;
    [SerializeField] public Seedling seedling;

    private enum State
    {
        WaitingToStart,
        GamePlaying,
        GameOver,
    }

    private State state;
    private float waitingToStartTimer = 2f;
    private float gamePlayingTimer = 100f;
    private bool isGamePaused = false;

    private void Awake()
    {
        Instance = this;
        state = State.WaitingToStart;
    }

    private void Start()
    {
        gamePauseUI.OnGamePaused += GamePauseUI_OnGamePaused;
        gamePauseUI.OnGameUnpaused += GamePauseUI_OnGameUnpaused;
        seedling.OnSeedlingDead += Seedling_OnSeedlingDead;

    }

    private void Seedling_OnSeedlingDead(object sender, EventArgs e)
    {
        state = State.GameOver;
    }

    private void GamePauseUI_OnGameUnpaused(object sender, EventArgs e)
    {
        ToggleGamePause();
    }

    private void GamePauseUI_OnGamePaused(object sender, EventArgs e)
    {
        ToggleGamePause();
    }

    private void Update()
    {
        switch (state)
        {
            case State.WaitingToStart:
                waitingToStartTimer -= Time.deltaTime;
                if (waitingToStartTimer < 0f) state = State.GamePlaying;
                OnStateChanged?.Invoke(this, EventArgs.Empty);
                break;
            case State.GamePlaying:
                gamePlayingTimer -= Time.deltaTime;
                if (gamePlayingTimer < 0f) state = State.GameOver;
                OnStateChanged?.Invoke(this, EventArgs.Empty);
                break;
            case State.GameOver:
                Time.timeScale = 0f;
                OnStateChanged?.Invoke(this, EventArgs.Empty);
                break;
            
        }

        if(gamePlayingTimer <= 50f) {
            OnSpecialEnemySpawned?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsGamePlaying()
    {
        return state == State.GamePlaying;
    }

    public void ToggleGamePause()
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused)
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;
    }

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }
}
