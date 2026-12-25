using UnityEngine;

public class CelestialLabel : MonoBehaviour
{
    public GameObject canvaObject;

    [SerializeField, Min(0f), Tooltip("Maximum label distance in world units. Zero shows the label at any distance.")]
    private float maxDistance;

    private Transform canvasTransform;
    private Transform cameraTransform;

    private void Awake()
    {
        if (canvaObject == null || !canvaObject.TryGetComponent(out Canvas canvas) || canvas.worldCamera == null)
        {
            Debug.LogError("CelestialLabel needs a canvas with an assigned camera.", this);
            enabled = false;
            return;
        }

        canvasTransform = canvas.transform;
        cameraTransform = canvas.worldCamera.transform;
        SetVisible(false);
    }

    public void SetVisible(bool visible)
    {
        enabled = visible && cameraTransform != null;
        if (enabled)
        {
            UpdateCanvas();
        }
        else if (canvaObject != null)
        {
            canvaObject.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        UpdateCanvas();
    }

    private void UpdateCanvas()
    {
        Vector3 direction = canvasTransform.position - cameraTransform.position;
        float distanceSquared = direction.sqrMagnitude;
        bool inRange = maxDistance <= 0f || distanceSquared <= maxDistance * maxDistance;
        if (canvaObject.activeSelf != inRange)
        {
            canvaObject.SetActive(inRange);
        }

        if (inRange && distanceSquared > 0.000001f)
        {
            // The front of a world-space canvas faces along its local negative Z axis.
            canvasTransform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }
    }
}
