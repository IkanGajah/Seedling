using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SceneChange : MonoBehaviour
{
    [SerializeField] private Image image;
    private float fadeInDuration = 1.5f;   // clear -> black
    private float blackHold = 0.375f;       // brief pause at full black
    private float fadeOutDuration = 1.5f;  // black -> clear

    private void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(FadeOut());
    }
    public void Load(string sceneName)
    {
        Time.timeScale = 1f;
        StopAllCoroutines();
        StartCoroutine(Loader(sceneName));
    }

    #if UNITY_EDITOR
    // Kept so existing editor / button usage with a SceneAsset still works.
    public void Load(SceneAsset sceneAsset)
    {
        Time.timeScale = 1f;
        Load(sceneAsset.name);
    }
    #endif

    private IEnumerator Loader(string sceneName)
    {
        image.raycastTarget = true; // block extra clicks during transition
        Color c = image.color;
        float startAlpha = c.a;
        float t = 0f;

        while (t < fadeInDuration)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / fadeInDuration));
            c.a = Mathf.Lerp(startAlpha, 1f, k);
            image.color = c;
            yield return null;
        }

        c.a = 1f;
        image.color = c;
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeOut()
    {
        image.raycastTarget = true;
        Color c = image.color;
        c.a = 1f;
        image.color = c;

        yield return null; // skip scene-load spike

        // Hold solid black briefly so the cut registers cleanly
        float hold = 0f;
        while (hold < blackHold)
        {
            hold += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            yield return null;
        }

        float t = 0f;
        while (t < fadeOutDuration)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / fadeOutDuration));
            c.a = 1f - k;
            image.color = c;
            yield return null;
        }

        c.a = 0f;
        image.color = c;
        image.raycastTarget = false;
    }

    public static void Quit() {
        Application.Quit();
    }
}
