using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(PlayerInput))]
public class Scroll : MonoBehaviour
{
    [SerializeField] float swipeSpeed = 2;
    [SerializeField] float swipeThreshold = 30f;
    Vector2 swipeDirection;
    bool hasSwiped = false;

    int nextPivotTransform;
    Camera mainCamera;
    private void Awake()
    {
        mainCamera = Camera.main;
        nextPivotTransform = 0;
    }
    public void SwipeVehicles(InputAction.CallbackContext onSwipe)
    {
        if (!onSwipe.performed)
            return;

        swipeDirection = onSwipe.ReadValue<Vector2>();

        List<Transform> pivots = Inventory.inventory.GetPivots();

        if (pivots.Count == 0)
            return;

        if (swipeDirection.x > 0)
        {
            nextPivotTransform++;
        }
        else
        {
            nextPivotTransform--;
        }

        nextPivotTransform = Mathf.Clamp( nextPivotTransform, 0, pivots.Count - 1);

        Inventory.inventory.ChangeCurrentCar(nextPivotTransform);

        hasSwiped = true;

        print("Swipe a: " + swipeDirection);
    }
    private void Update()
    {
        if (hasSwiped)
        {
            Vector3 currentPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            Vector3 startPosition = Touchscreen.current.primaryTouch.startPosition.ReadValue();
            mainCamera.TryGetComponent(out CameraMinigame1 cameraMinigame1);
            if (swipeThreshold * swipeThreshold < (currentPosition - startPosition).sqrMagnitude)
            {
                mainCamera.transform.position = Vector3.MoveTowards(mainCamera.transform.position, Inventory.inventory.GetPivots()[nextPivotTransform].position, swipeSpeed * Time.deltaTime);
            }
            if (!Touchscreen.current.primaryTouch.press.IsPressed())
            {
                hasSwiped = false;
                swipeDirection = Vector2.zero;
                List<Transform> pivots = Inventory.inventory.GetPivots();
                for (int i = 0; i < pivots.Count; i++)
                {
                    Vector3 distance = mainCamera.transform.position - pivots[i].position;
                    if (distance.sqrMagnitude < cameraMinigame1.GetRadius() * cameraMinigame1.GetRadius())
                    {
                        cameraMinigame1.SwipeCamera(pivots[i]);
                        break;
                    }
                }
            }
        }
    }
}
