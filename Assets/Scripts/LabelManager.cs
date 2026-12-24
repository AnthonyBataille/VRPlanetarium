using UnityEngine;
using UnityEngine.InputSystem;

public class LabelManager : MonoBehaviour
{
    public InputActionReference toggleLabelsAction;
    private InputAction toggleAction;
    private CelestialLabel[] labels;
    private bool labelvisible = false;

    void Awake()
    {
        labels = FindObjectsByType<CelestialLabel>();
    }

    public void ToggleLabels()
    {
        labelvisible = !labelvisible;

        foreach (var label in labels)
        {
            label.SetVisible(labelvisible);
        }
    }

    void OnEnable()
    {
        toggleAction = toggleLabelsAction != null ? toggleLabelsAction.action : null;
        if (toggleAction == null)
        {
            Debug.LogWarning("LabelManager needs a label toggle input action.", this);
            return;
        }

        toggleAction.performed += OnToggle;
    }

    void OnDisable()
    {
        if (toggleAction != null)
        {
            toggleAction.performed -= OnToggle;
            toggleAction = null;
        }
    }

    private void OnToggle(InputAction.CallbackContext ctx)
    {
        ToggleLabels();
    }
}
