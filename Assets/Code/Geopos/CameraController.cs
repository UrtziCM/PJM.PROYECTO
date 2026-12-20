using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; 
    public Vector3 targetOffset = new Vector3(0f, 1.2f, 0f); 
    public float rotationSpeed = 0.25f;
    public float rotationSmoothTime = 0.08f;
    public float minDistance = 6f;
    public float maxDistance = 18f;
    public float minPitchAngle = 25f; 
    public float maxPitchAngle = 55f; 
    public float pinchZoomSpeed = 0.02f;
    public float mouseScrollSpeed = 5f;
    public float zoomSmoothTime = 0.1f;

    private float currentYaw;
    private float targetYaw;
    private float yawVelocity;

    private float currentDistance;
    private float targetDistance;
    private float distanceVelocity;

    void Start()
    {
        targetYaw = transform.eulerAngles.y;
        currentYaw = targetYaw;
        targetDistance = (minDistance + maxDistance) * 0.5f;
        currentDistance = targetDistance;
    }

    void LateUpdate()
    {
        if (target == null) return;
        HandleInput();
        currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, rotationSmoothTime);
        currentDistance = Mathf.SmoothDamp(currentDistance, targetDistance, ref distanceVelocity, zoomSmoothTime);

        float zoomPercent = Mathf.InverseLerp(minDistance, maxDistance, currentDistance);
        float currentPitch = Mathf.Lerp(minPitchAngle, maxPitchAngle, zoomPercent);

        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 focusPoint = target.position + targetOffset;
        Vector3 desiredPosition = focusPoint - (rotation * Vector3.forward * currentDistance);
        transform.position = desiredPosition;
        transform.rotation = rotation;
    }

    private void HandleInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                targetYaw += touch.deltaPosition.x * rotationSpeed;
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

            targetDistance += deltaMagnitudeDiff * pinchZoomSpeed;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

    }
}