using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameProgress
{
    private const string ResumeSceneKey = "ResumeScene";
    private const string LegacyUnlockedStageKey = "UnlockedStage";

    private static readonly string[] SceneOrder =
    {
        "StoryFirstScene",
        "GameplayScene",
        "StoryAfterFirstScene",
        "GameplayScene2",
        "StoryAfterFirstScene 1",
        "GameplayScene3",
        "StoryEndScene",
    };

    private static string FirstScene => SceneOrder[0];

    public static string CurrentScene
    {
        get
        {
            MigrateLegacyProgress();

            string saved = PlayerPrefs.GetString(ResumeSceneKey, FirstScene);
            return Array.IndexOf(SceneOrder, saved) >= 0 ? saved : FirstScene;
        }
    }

    public static bool HasProgress => CurrentScene != FirstScene;

    public static string GetSceneToLoad()
    {
        return CurrentScene;
    }

    public static void CompleteStage(string gameplaySceneName)
    {
        if (!gameplaySceneName.StartsWith("GameplayScene")) return;

        int index = Array.IndexOf(SceneOrder, gameplaySceneName);
        if (index < 0) return;

        SaveFurthest(index + 1);
    }

    public static void ReachScene(string sceneName)
    {
        int index = Array.IndexOf(SceneOrder, sceneName);
        if (index < 0) return;

        SaveFurthest(index);
    }

    public static void CompleteGame()
    {
        Reset();
    }

    public static void Reset()
    {
        PlayerPrefs.DeleteKey(ResumeSceneKey);
        PlayerPrefs.DeleteKey(LegacyUnlockedStageKey);
        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        MigrateLegacyProgress();

        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ReachScene(scene.name);
    }

    private static void SaveFurthest(int sceneIndex)
    {
        if (sceneIndex < 0 || sceneIndex >= SceneOrder.Length) return;

        int currentIndex = Array.IndexOf(
            SceneOrder,
            PlayerPrefs.GetString(ResumeSceneKey, FirstScene));

        if (currentIndex < 0) currentIndex = 0;
        if (sceneIndex <= currentIndex) return;

        PlayerPrefs.SetString(ResumeSceneKey, SceneOrder[sceneIndex]);
        PlayerPrefs.Save();
    }

    private static void MigrateLegacyProgress()
    {
        if (PlayerPrefs.HasKey(ResumeSceneKey) || !PlayerPrefs.HasKey(LegacyUnlockedStageKey)) return;

        int unlocked = PlayerPrefs.GetInt(LegacyUnlockedStageKey, 0);
        string scene = FirstScene;

        switch (unlocked)
        {
            case 2: scene = "StoryAfterFirstScene"; break;
            case 3: scene = "StoryAfterFirstScene 1"; break;
            case 4: scene = FirstScene; break;
        }

        PlayerPrefs.SetString(ResumeSceneKey, scene);
        PlayerPrefs.DeleteKey(LegacyUnlockedStageKey);
        PlayerPrefs.Save();
    }
}
