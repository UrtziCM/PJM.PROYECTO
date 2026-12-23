using UnityEngine;
using Unity.Mathematics;
using CesiumForUnity;

[RequireComponent(typeof(CesiumGlobeAnchor))]
[RequireComponent(typeof(Collider))]
public class SimpleStop : MonoBehaviour
{
    [Header("Cesium Coordinates")]
    public double longitude;
    public double latitude;
    public double height;

    void Start()
    {
        // Position the object on the Cesium globe
        CesiumGlobeAnchor anchor = GetComponent<CesiumGlobeAnchor>();
        anchor.longitudeLatitudeHeight = new double3(longitude, latitude, height);
    }

    // Legacy Input System: Fires on mouse click or mobile screen tap
    void OnMouseDown()
    {
        OnStopClicked();
    }

    private async void OnStopClicked()
    {
        PlayerData data = await FirebaseManager.instance.GetPlayerDataOnSever();
        data.Metal += UnityEngine.Random.Range(0, 25);
        data.Rubber += UnityEngine.Random.Range(0, 25);
        data.Electronics += UnityEngine.Random.Range(0, 25);
        Debug.Log(data.Electronics);
        FirebaseManager.instance.SetPlayerData(data);
    }
}
