using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneTransition
{
    public bool IsLoading { get; private set; }

    public void Load(MonoBehaviour owner, string sceneName, FadeCanvas fade, bool fadeToBlack)
    {
        if (IsLoading)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Cannot load scene '{sceneName}'. Check the build scene list.", owner);
            return;
        }

        IsLoading = true;
        owner.StartCoroutine(LoadScene(sceneName, fade, fadeToBlack));
    }

    private IEnumerator LoadScene(string sceneName, FadeCanvas fade, bool fadeToBlack)
    {
        if (fade != null && fade.isActiveAndEnabled)
        {
            if (fadeToBlack)
            {
                fade.QuickFadeIn();
            }
            else
            {
                fade.QuickFadeOut();
            }

            yield return fade.CurrentRoutine;
        }

        // The destination scene starts with normal game time.
        Time.timeScale = 1f;
        yield return SceneManager.LoadSceneAsync(sceneName);
        IsLoading = false;
    }
}
