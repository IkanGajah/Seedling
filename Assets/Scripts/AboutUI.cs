using UnityEngine;

public class AboutUI : MonoBehaviour
{
    [SerializeField] private Transform about;

    private void Start()
    {
        Hide();
    }

    public void Show()
    {
        about.gameObject.SetActive(true);
    }
    public void Hide()
    {
        about.gameObject.SetActive(false);
    }
}
