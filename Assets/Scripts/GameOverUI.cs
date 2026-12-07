using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private GameObject nextButton;
    private bool isPlayed = false;
    private void Start()
    {
        GameManager.Instance.OnStateChanged += Instance_OnStateChanged;
        Hide();
        nextButton.gameObject.SetActive(false);
    }

    private void Instance_OnStateChanged(object sender, System.EventArgs e)
    {
        if (GameManager.Instance.IsGameOver() && GameManager.Instance.IsGameLose() && !isPlayed)
        {
            isPlayed = true;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayKalah();
            }
            titleText.text = "YOU LOSE!";
            Show();
        }
        else if (GameManager.Instance.IsGameOver() && GameManager.Instance.IsGameWin() && !isPlayed)
        {
            isPlayed = true;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMenang();
            }
            nextButton.gameObject.SetActive(true);
            titleText.text = "YOU WIN!";
            Show();
        }
        else if (GameManager.Instance.IsGameOver() && GameManager.Instance.IsGameWin() || GameManager.Instance.IsGameOver() && GameManager.Instance.IsGameLose())
            Show();
        else
            Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
