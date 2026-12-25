using UnityEngine;
using UnityEngine.InputSystem;

public class AnimationManager : MonoBehaviour
{
    public InputActionReference menuButtonAction;

    private InputAction pauseAction;
    private Rotation[] rotations;
    private bool isPaused = false;

    private void Awake()
    {
        rotations = FindObjectsByType<Rotation>();
    }

    private void OnEnable()
    {
        pauseAction = menuButtonAction != null ? menuButtonAction.action : null;
        if (pauseAction == null)
        {
            Debug.LogWarning("AnimationManager needs Gameplay/Pause assigned to Menu Button Action to toggle motion.", this);
            return;
        }

        pauseAction.performed += TogglePause;
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= TogglePause;
            pauseAction = null;
        }
    }

    private void TogglePause(InputAction.CallbackContext ctx)
    {
        SetPaused(!isPaused);
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;

        foreach (var rot in rotations)
        {
            rot.enabled = !isPaused;
        }
    }
}
