using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private GameObject nextButton;
    private void Start()
    {
        GameManager.Instance.OnStateChanged += Instance_OnStateChanged;
        Hide();
        nextButton.gameObject.SetActive(false);
    }

    private void Instance_OnStateChanged(object sender, System.EventArgs e)
    {
        if (GameManager.Instance.IsGameOver() && GameManager.Instance.IsGameLose())
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayKalah();
            }
            titleText.text = "YOU LOSE!";
            Show();
        }
        else if (GameManager.Instance.IsGameOver() && GameManager.Instance.IsGameWin())
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMenang();
            }
            nextButton.gameObject.SetActive(true);
            titleText.text = "YOU WIN!";
            Show();
        }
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
