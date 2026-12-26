using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

public class JoystickTurnProvider : LocomotionProvider, IXRBodyTransformation
{
    [SerializeField] private InputActionReference turnAction;
    [SerializeField] private InputActionReference resetPitchAction;
    [SerializeField] private InputActionReference togglePitchAction;

    [SerializeField, Min(0f)] private float yawSpeed = 60f;
    [SerializeField, Min(0f)] private float pitchSpeed = 30f;
    [SerializeField, Range(0f, 89f)] private float pitchLimit = 80f;
    [SerializeField] private bool pitchEnabled = true;

    private float pitch;
    private Quaternion appliedTilt = Quaternion.identity;
    private Vector2 delta;
    private bool resetRequested;

    private void Update()
    {
        // The scene's Input Action Manager owns the lifetime of these actions.
        if (togglePitchAction.action.WasPressedThisFrame())
        {
            pitchEnabled = !pitchEnabled;
        }

        resetRequested = !pitchEnabled || resetPitchAction.action.WasPressedThisFrame();
        Vector2 stick = Vector2.ClampMagnitude(turnAction.action.ReadValue<Vector2>(), 1f);
        delta = new Vector2(stick.x * yawSpeed, resetRequested ? 0f : stick.y * pitchSpeed) * Time.deltaTime;

        // While tilted, follow changes in headset heading to keep the horizon level.
        if (delta == Vector2.zero && pitch == 0f)
        {
            TryEndLocomotion();
            return;
        }

        TryStartLocomotionImmediately();
        TryQueueTransformation(this);
    }

    public void Apply(XRMovableBody body)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        Transform origin = body.originTransform;
        Transform head = body.xrOrigin.Camera.transform;
        Vector3 pivot = head.position;
        pitch = resetRequested ? 0f : Mathf.Clamp(pitch + delta.y, -pitchLimit, pitchLimit);

        // Remove the previous artificial pitch before turning around world up.
        Quaternion level = Quaternion.AngleAxis(delta.x, Vector3.up) * Quaternion.Inverse(appliedTilt);
        Quaternion tracked = level * head.rotation;
        // Extract heading around world up, even when looking straight up or down.
        Quaternion heading = new Quaternion(0f, tracked.y, 0f, tracked.w).normalized;
        appliedTilt = Quaternion.AngleAxis(-pitch, heading * Vector3.right);
        Quaternion rotation = appliedTilt * level;
        origin.SetPositionAndRotation(pivot + rotation * (origin.position - pivot), rotation * origin.rotation);
    }
}
