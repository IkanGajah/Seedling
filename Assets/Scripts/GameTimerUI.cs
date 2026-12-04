using UnityEngine;
using UnityEngine.UI;

public class GameTimerUI : MonoBehaviour
{
    [SerializeField] private Image barImage;

    private void Start()
    {
        barImage.fillAmount = 0f;
    }
    private void Update()
    {
        barImage.fillAmount = GameManager.Instance.CurrentTimer();   
    }
}
