using System;
using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event EventHandler OnStateChanged;

    [SerializeField] public GamePauseUI gamePauseUI;
    [SerializeField] public Seedling seedling;

    private enum State
    {
        WaitingToStart,
        GamePlaying,
        GameOver,
    }

    [SerializeField] private bool timerEndsRound = true;
    private State state;
    private float waitingToStartTimer = 2f;
    private float gamePlayingTimer = 60f;
    private float gamePlayingTimerMax = 60f;
    private bool isGamePaused = false;
    private bool isWin = false;
    private bool isLose = false;
    private bool isFinalWave = false;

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
                    if (timerEndsRound)
                    {
                        isWin = true;
                        GameProgress.CompleteStage(SceneManager.GetActiveScene().name);
                    }
                    else
                    {
                        isLose = true;
                    }
                    SetState(State.GameOver);
                }

                if (!isFinalWave && gamePlayingTimer <= 30f)
                {
                    Debug.Log("FINAL WAVE");
                    isFinalWave = true;
                }
                break;

            case State.GameOver:
                Time.timeScale = 0f;
                OnStateChanged?.Invoke(this, EventArgs.Empty);
                break;
        }
    }
    public void Win()
    {
        if (state != State.GamePlaying) return;
        isWin = true;
        GameProgress.CompleteStage(SceneManager.GetActiveScene().name);
        SetState(State.GameOver);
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
    
    public bool IsFinalWave()
    {
        return isFinalWave;
    }
}
