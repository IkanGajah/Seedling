using UnityEngine;

public class GameProgress : MonoBehaviour
{
    private const string ProgressKey = "UnlockedStage";

    // 0 = belum pernah menang stage apa pun
    // 2 = stage 2 terbuka
    // 3 = stage 3 terbuka
    // 4 = game sudah tamat
    private const int Completed = 4;

    public static int UnlockedStage => PlayerPrefs.GetInt(ProgressKey, 0);

    public static bool HasProgress =>
        UnlockedStage >= 2 && UnlockedStage < Completed;

    public static string GetSceneToLoad()
    {
        switch (UnlockedStage)
        {
            case 2: return "GameplayScene2";
            case 3: return "GameplayScene3";
            default: return "StoryFirstScene"; // baru atau sudah tamat
        }
    }

    public static void CompleteStage(string gameplaySceneName)
    {
        int unlocked = 0;

        switch (gameplaySceneName)
        {
            case "GameplayScene": unlocked = 2; break;
            case "GameplayScene2": unlocked = 3; break;
            case "GameplayScene3": unlocked = Completed; break;
            default: return;
        }

        PlayerPrefs.SetInt(ProgressKey, Mathf.Max(UnlockedStage, unlocked));
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        PlayerPrefs.DeleteKey(ProgressKey);
        PlayerPrefs.Save();
    }
}
