using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(PlayerInput))]
public class Scroll : MonoBehaviour
{
    [SerializeField] float swipeSpeed = 2;
    [SerializeField] float swipeThreshold = 30f;
    Vector2 swipeDirection;
    bool hasSwiped = false;
    Transform currentCarTransform;
    Camera mainCamera;
    private void Awake()
    {
        mainCamera = Camera.main;
    }
    public void SwipeVehicles(InputAction.CallbackContext onSwipe)
    {
        if (onSwipe.performed)
        {
            hasSwiped = true;
            swipeDirection = onSwipe.ReadValue<Vector2>();
            swipeDirection = new Vector2(swipeDirection.x, 0).normalized;
            currentCarTransform = Inventory.inventory.GetCurrentCarTransform();
            print("Swipe a: " + swipeDirection);
        }
        else if (onSwipe.canceled)
        {
            print("Swipe released");
            
        }
    }
    private void Update()
    {
        if (hasSwiped)
        {
            Vector3 currentPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            Vector3 startPosition = Touchscreen.current.primaryTouch.startPosition.ReadValue();
            if (swipeThreshold * swipeThreshold < (currentPosition - startPosition).sqrMagnitude)
            {
                float distance = Mathf.Abs(mainCamera.transform.position.z - currentCarTransform.position.z);
                currentPosition.z = distance;
                currentCarTransform.position = Vector3.MoveTowards(currentCarTransform.position,
                    mainCamera.ScreenToWorldPoint(currentPosition) * swipeDirection, swipeSpeed * Time.deltaTime);
            }
            if (!Touchscreen.current.primaryTouch.press.IsPressed())
            {
                hasSwiped = false;
                swipeDirection = Vector2.zero;
                Transform[] pivots = Inventory.inventory.GetPivots();
                currentCarTransform.TryGetComponent(out Car car);
                print(car.GetCarRadius().ToString());
                for (int i = 0; i < pivots.Length; i++)
                {
                    float distance = (pivots[i].position - currentCarTransform.position).sqrMagnitude;
                    if (car.GetCarRadius() * car.GetCarRadius() >= distance)
                    {
                        currentCarTransform.position = pivots[i].position;
                        break;
                    }
                }
            }
        }
    }
}
