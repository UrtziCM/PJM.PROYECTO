using CesiumForUnity;
using System;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(CesiumGlobeAnchor))]
public class CesiumDistanceTracker : MonoBehaviour
{
    public double minStepMeters = 0.01;
    public double TotalDistanceMeters { get; private set; }
    public double CurrentSpeedMetersPerSecond { get; private set; }
    private CesiumGlobeAnchor globeAnchor;
    private double3 _previousEcef;
    private bool _initialized;

    private void Awake()
    {
        globeAnchor = GetComponent<CesiumGlobeAnchor>();
    }

    private void Start()
    {
        ResetTracker();
    }

    private void LateUpdate()
    {
        globeAnchor.Sync();
        double3 currentEcef = globeAnchor.positionGlobeFixed;

        if (!_initialized)
        {
            _previousEcef = currentEcef;
            _initialized = true;
            return;
        }

        double step = math.length(currentEcef - _previousEcef);
        if (step >= minStepMeters)
        {
            TotalDistanceMeters += step;
            CurrentSpeedMetersPerSecond = Time.deltaTime > 0f ? step / Time.deltaTime : 0.0;
            _previousEcef = currentEcef;
        }
        else
        {
            CurrentSpeedMetersPerSecond = 0.0;
        }
        if (TotalDistanceMeters > 10000)
        {
            GiftCar();
            ResetTracker();
        }
    }

    private void GiftCar()
    {
        
    }

    public void ResetTracker()
    {
        globeAnchor.Sync();
        _previousEcef = globeAnchor.positionGlobeFixed;
        TotalDistanceMeters = 0.0;
        CurrentSpeedMetersPerSecond = 0.0;
        _initialized = true;
    }
}