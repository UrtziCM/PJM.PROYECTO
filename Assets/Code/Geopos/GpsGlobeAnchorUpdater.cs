using System.Collections;
using UnityEngine;
using Unity.Mathematics;
using CesiumForUnity;
#if PLATFORM_ANDROID
using UnityEngine.Android;
#endif

[RequireComponent(typeof(CesiumGlobeAnchor))]
public class GpsGlobeAnchorUpdater : MonoBehaviour
{
    [Header("GPS & Compass Settings")]
    public float updateIntervalSeconds = 5.0f;
    public float desiredAccuracyInMeters = 5.0f;
    public float updateDistanceInMeters = 1.0f;
    public bool useCompassHeading = true;
    public float headingOffset = 0.0f;

    [Header("Height Handling")]
    public bool useGpsAltitude = true;
    public double manualHeight = 50.0;

    [Header("Current Telemetry (Read-Only)")]
    [SerializeField] private double currentLongitude;
    [SerializeField] private double currentLatitude;
    [SerializeField] private double currentHeight;
    [SerializeField] private float currentHeading;
    [SerializeField] private string gpsStatus = "Initializing";

    private CesiumGlobeAnchor _globeAnchor;
    private Coroutine _gpsCoroutine;

    private void Awake()
    {
        _globeAnchor = GetComponent<CesiumGlobeAnchor>();
        _globeAnchor.detectTransformChanges = false;
    }

    private void OnEnable()
    {
        _gpsCoroutine = StartCoroutine(StartAndPollGps());
    }

    private void OnDisable()
    {
        if (_gpsCoroutine != null)
        {
            StopCoroutine(_gpsCoroutine);
        }

        if (Input.compass.enabled)
        {
            Input.compass.enabled = false;
        }

        if (Input.location.status == LocationServiceStatus.Running)
        {
            Input.location.Stop();
            gpsStatus = "Stopped";
        }
    }

    private IEnumerator StartAndPollGps()
    {
#if PLATFORM_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            yield return new WaitForSeconds(1.0f);
        }
#endif

        if (!Input.location.isEnabledByUser)
        {
            gpsStatus = "GPS disabled by user";
            Debug.LogWarning("[GpsGlobeAnchorUpdater] Location services are not enabled by the user.");
            yield break;
        }

        if (useCompassHeading)
        {
            Input.compass.enabled = true;
        }

        Input.location.Start(desiredAccuracyInMeters, updateDistanceInMeters);
        gpsStatus = "Starting GPS...";

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1.0f);
            maxWait--;
        }

        if (maxWait <= 0)
        {
            gpsStatus = "Timed out";
            Debug.LogWarning("[GpsGlobeAnchorUpdater] GPS initialization timed out.");
            yield break;
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            gpsStatus = "Failed to determine location";
            Debug.LogError("[GpsGlobeAnchorUpdater] Unable to determine device location.");
            yield break;
        }

        gpsStatus = "Running";
        WaitForSeconds waitInterval = new WaitForSeconds(updateIntervalSeconds);

        while (Input.location.status == LocationServiceStatus.Running)
        {
            LocationInfo data = Input.location.lastData;

            currentLongitude = data.longitude;
            currentLatitude = data.latitude;
            currentHeight = useGpsAltitude ? data.altitude : manualHeight;

            _globeAnchor.longitudeLatitudeHeight = new double3(
                currentLongitude,
                currentLatitude,
                currentHeight
            );

            if (useCompassHeading && Input.compass.enabled)
            {
                currentHeading = Input.compass.trueHeading + headingOffset;
                _globeAnchor.rotationEastUpNorth = Quaternion.Euler(0f, currentHeading, 0f);
            }

            yield return waitInterval;
        }
    }
}
