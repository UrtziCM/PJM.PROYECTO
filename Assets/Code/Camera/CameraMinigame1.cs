using UnityEngine;

public class CameraMinigame1 : MonoBehaviour
{
    float radius = 9.1f;
    public void SwipeCamera(Transform targetPivot)
    {
        this.transform.position = targetPivot.position;
    }
    public float GetRadius()
    {
        return radius;
    }
}
