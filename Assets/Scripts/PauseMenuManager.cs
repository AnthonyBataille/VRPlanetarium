using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Menu")]
    [SerializeField] private GameObject pauseMenuCanvas;

    [Header("XR")]
    [SerializeField] private Transform xrCamera;
    [SerializeField] private InputActionReference pauseAction;

    [Header("Locomotion")]
    [SerializeField] private Behaviour continuousMoveProvider;
    [SerializeField] private Behaviour continuousTurnProvider;

    [Header("User input")]
    [SerializeField] private LabelManager labelManager;
    [SerializeField] private AnimationManager animationManager;

    [Header("Menu Placement")]
    [SerializeField] private float distanceFromCamera = 1.0f;
    [SerializeField] private float verticalOffset = 0.0f;

    [Header("Scene Navigation")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private FadeCanvas screenFade;

    private readonly SceneTransition transition = new SceneTransition();
    private readonly List<Behaviour> controlsToRestore = new List<Behaviour>(4);
    private InputAction menuAction;
    private bool isPaused;

    private void Awake()
    {
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }

        isPaused = false;
    }

    private void OnEnable()
    {
        menuAction = pauseAction != null ? pauseAction.action : null;
        if (menuAction == null)
        {
            Debug.LogWarning("PauseMenuManager needs Gameplay/PauseMenu assigned to Pause Action.", this);
            return;
        }

        menuAction.performed += OnPauseActionPerformed;
    }

    private void OnDisable()
    {
        if (menuAction != null)
        {
            menuAction.performed -= OnPauseActionPerformed;
            menuAction = null;
        }
    }

    private void OnPauseActionPerformed(InputAction.CallbackContext context)
    {
        TogglePauseMenu();
    }

    public void TogglePauseMenu()
    {
        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        if (isPaused || transition.IsLoading)
        {
            return;
        }

        isPaused = true;
        if (animationManager != null)
        {
            animationManager.SetPaused(true);
        }

        DisableForMenu(continuousMoveProvider);
        DisableForMenu(continuousTurnProvider);
        DisableForMenu(labelManager);
        DisableForMenu(animationManager);
        PositionMenuInFrontOfCamera();
        pauseMenuCanvas.SetActive(true);
    }

    public void Resume()
    {
        if (!isPaused || transition.IsLoading)
        {
            return;
        }

        isPaused = false;
        pauseMenuCanvas.SetActive(false);

        foreach (var control in controlsToRestore)
        {
            if (control != null)
            {
                control.enabled = true;
            }
        }
        controlsToRestore.Clear();

        // Resume always restarts motion, even if A froze it before the menu opened.
        if (animationManager != null)
        {
            animationManager.SetPaused(false);
        }
    }

    public void BackToMainMenu()
    {
        transition.Load(this, mainMenuSceneName, screenFade, fadeToBlack: true);
    }

    private void DisableForMenu(Behaviour control)
    {
        if (control != null && control.enabled)
        {
            controlsToRestore.Add(control);
            control.enabled = false;
        }
    }

    private void PositionMenuInFrontOfCamera()
    {
        if (xrCamera == null || pauseMenuCanvas == null)
        {
            return;
        }

        Vector3 horizontalForward = xrCamera.forward;
        horizontalForward.y = 0.0f;

        if (horizontalForward.sqrMagnitude < 0.001f)
        {
            horizontalForward = xrCamera.forward;
        }

        horizontalForward.Normalize();

        Vector3 menuPosition =
            xrCamera.position +
            horizontalForward * distanceFromCamera +
            Vector3.up * verticalOffset;

        pauseMenuCanvas.transform.position = menuPosition;

        Vector3 directionFromCamera =
            pauseMenuCanvas.transform.position - xrCamera.position;

        pauseMenuCanvas.transform.rotation =
            Quaternion.LookRotation(directionFromCamera.normalized, Vector3.up);
    }
}
