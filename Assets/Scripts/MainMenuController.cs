using TMPro;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private SceneChange sceneChange;
    [SerializeField] private TextMeshProUGUI playLabel; 

    private void Start()
    {
        UpdatePlayLabel();
    }

    public void Play()
    {
        sceneChange.Load(GameProgress.GetSceneToLoad());
    }

    public void ResetProgress()
    {
        GameProgress.Reset();
        UpdatePlayLabel();
    }

    private void UpdatePlayLabel()
    {
        if (playLabel == null) return;
        playLabel.text = GameProgress.HasProgress ? "CONTINUE" : "PLAY";
    }
}