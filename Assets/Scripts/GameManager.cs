using System;
using System.Data.SqlTypes;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event EventHandler OnSpecialEnemySpawned;
    public event EventHandler OnStateChanged;
    public event EventHandler OnTimerChanged;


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
    private float gamePlayingTimerMax = 100f;
    private bool isGamePaused = false;
    private bool isWin = false;
    private bool isLose = false;
    private bool isSecondRound = false;
    private bool isSpecialEnemySpawned = false;

    private void Awake()
    {
        Instance = this;
        SetState(State.WaitingToStart);
    }

    private void Start()
    {
        gamePauseUI.OnGamePaused += GamePauseUI_OnGamePaused;
        gamePauseUI.OnGameUnpaused += GamePauseUI_OnGameUnpaused;
        seedling.OnSeedlingDead += Seedling_OnSeedlingDead;

    }

    private void Seedling_OnSeedlingDead(object sender, EventArgs e)
    {
        isLose = true;
        SetState(State.GameOver);
    }

    private void GamePauseUI_OnGameUnpaused(object sender, EventArgs e)
    {
        ToggleGamePause();
    }

    private void GamePauseUI_OnGamePaused(object sender, EventArgs e)
    {
        ToggleGamePause();
    }

    private void SetState(State newState)
    {
        if (state == newState) return;
        state = newState;
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Update()
    {
        switch (state)
        {
            case State.WaitingToStart:
                waitingToStartTimer -= Time.deltaTime;
                if (waitingToStartTimer < 0f) SetState(State.GamePlaying);
                break;

            case State.GamePlaying:
                gamePlayingTimer -= Time.deltaTime;
                if (gamePlayingTimer <= 0f) {
                    isWin = true;
                    SetState(State.GameOver);
                }

                if (gamePlayingTimer <= 50f && isSecondRound)
                {
                    OnSpecialEnemySpawned?.Invoke(this, EventArgs.Empty);
                    isSpecialEnemySpawned = true;
                }
                


                break;

            case State.GameOver:
                Time.timeScale = 0f;
                OnStateChanged?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    public bool IsGamePlaying()
    {
        return state == State.GamePlaying;
    }

    public float CurrentTimer()
    {
        return (float)gamePlayingTimer / gamePlayingTimerMax;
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

    public bool IsGameWin()
    {
        return isWin;
    }
    
    public bool IsGameLose()
    {
        return isLose;
    }
}
