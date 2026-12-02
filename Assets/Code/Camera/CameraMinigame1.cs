using UnityEngine;

public class CameraMinigame1 : MonoBehaviour
{
    float radius = 9.1f;
    public void SwipeCamera(Transform targetPivot, float swipeSpeed)
    {
        this.transform.position = targetPivot.position;
    }
    public float GetRadius()
    {
        return radius;
    }
}
