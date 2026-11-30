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

    private void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(FadeOut());
    }

    // Runtime entry point: call this from any other script.
    public void Load(string sceneName)
    {
        Time.timeScale = 1f;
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
        float t = 0f;
        float dur = 1f;
        Color c = image.color;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            c.a = t / dur;
            image.color = c;
            yield return null;
        }
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeOut()
    {
        Color c = image.color;
        c.a = 1f;
        image.color = c;

        yield return null; // skip the heavy scene-load frame

        float t = 0f;
        float dur = 1.5f;
        while (t < dur)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            c.a = 1f - Mathf.Clamp01(t / dur);
            image.color = c;
            yield return null;
        }

        c.a = 0f;
        image.color = c;
    }

    public static void Quit() {
        Application.Quit();
    }
}
