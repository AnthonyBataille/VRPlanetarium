using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Runs the configured callbacks when this object's scene loads.
/// </summary>
public class OnSceneLoad : MonoBehaviour
{
    public UnityEvent OnLoad = new UnityEvent();

    private void OnEnable()
    {
        SceneManager.sceneLoaded += PlayEvent;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= PlayEvent;
    }

    private void PlayEvent(Scene scene, LoadSceneMode mode)
    {
        if (scene == gameObject.scene)
        {
            OnLoad.Invoke();
        }
    }
}
