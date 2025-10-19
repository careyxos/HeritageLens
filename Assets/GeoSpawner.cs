using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Google.XR.ARCoreExtensions;
using Unity.XR.CoreUtils;
using UnityEngine.XR.ARSubsystems;
using TMPro;

/// <summary>
/// Spawns historical 3D models at geospatial coordinates using ARCore Geospatial API.
/// Attach to an empty GameObject in your AR scene.
/// </summary>
public class GeoAnchorSpawner : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private ARAnchorManager anchorManager;
    [SerializeField] private XROrigin sessionOrigin;
    
    [Header("Geospatial Target")]
    [Tooltip("Latitude of Lingayen Capitol")]
    [SerializeField] private double targetLatitude = 16.0189;
    
    [Tooltip("Longitude of Lingayen Capitol")]
    [SerializeField] private double targetLongitude = 120.2358;
    
    [Tooltip("Altitude in meters (WGS84 ellipsoid height)")]
    [SerializeField] private double targetAltitude = 5.0;
    
    [Tooltip("Heading in degrees (0 = North, 90 = East)")]
    [SerializeField] private double targetHeading = 0.0;
    
    [Header("Historical Model Prefabs")]
    [SerializeField] private GameObject americanEraPrefab;
    [SerializeField] private GameObject japaneseEraPrefab;
    
    [Header("UI Feedback")]
    [SerializeField] private TMP_Text statusText;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;
    
    // Runtime state
    private ARGeospatialAnchor geospatialAnchor;
    private GameObject currentModel;
    private bool isAmericanEra = true;
    private AREarthManager earthManager;
    private bool anchorCreated = false;
    
    private void Start()
    {
        // Auto-find components if not assigned
        if (anchorManager == null)
            anchorManager = FindFirstObjectByType<ARAnchorManager>();
        
        if (sessionOrigin == null)
            sessionOrigin = FindFirstObjectByType<XROrigin>();
        
        earthManager = FindFirstObjectByType<AREarthManager>();
        
        if (earthManager == null)
        {
            Debug.LogError("AREarthManager not found! Ensure ARCore Extensions is configured.");
            UpdateStatus("ERROR: ARCore Extensions not configured");
            return;
        }
        
        UpdateStatus("Initializing ARCore Geospatial...");
        StartCoroutine(WaitForGeospatialLocalization());
    }
    
    /// <summary>
    /// Wait for ARCore Geospatial tracking to be available and accurate
    /// </summary>
    private IEnumerator WaitForGeospatialLocalization()
    {
        // Wait for AR session to initialize
        yield return new WaitUntil(() => ARSession.state == ARSessionState.SessionInitializing || 
                                         ARSession.state == ARSessionState.SessionTracking);
        
        if (ARSession.state != ARSessionState.SessionTracking)
        {
            UpdateStatus("AR Session failed to initialize");
            yield break;
        }
        
        // Check if Geospatial mode is supported
        var featureSupport = earthManager.IsGeospatialModeSupported(GeospatialMode.Enabled);
        
        if (featureSupport == FeatureSupported.Unknown)
        {
            yield return new WaitForSeconds(1f);
            featureSupport = earthManager.IsGeospatialModeSupported(GeospatialMode.Enabled);
        }
        
        if (featureSupport != FeatureSupported.Supported)
        {
            UpdateStatus($"Geospatial not supported: {featureSupport}");
            yield break;
        }
        
        UpdateStatus("Waiting for localization...");
        
        // Wait for tracking state to be good
        float timeout = 30f;
        float elapsed = 0f;
        
        while (elapsed < timeout)
        {
            var earthState = earthManager.EarthState;
            var trackingState = earthManager.EarthTrackingState;
            var pose = earthManager.CameraGeospatialPose;
            
            if (showDebugInfo)
            {
                Debug.Log($"Earth State: {earthState}, Tracking: {trackingState}, " +
                         $"Lat/Lon Accuracy: {pose.HorizontalAccuracy:F2}m, " +
                         $"Orientation Accuracy: {pose.OrientationYawAccuracy:F2}°");
            }
            
            // Check if localization is ready
            if (earthState == EarthState.Enabled && trackingState == TrackingState.Tracking)
            {
                // Wait for acceptable accuracy (VPS: <5m, GPS: <20m)
                if (pose.HorizontalAccuracy <= 20f && pose.OrientationYawAccuracy <= 25f)
                {
                    UpdateStatus($"Localized! Accuracy: {pose.HorizontalAccuracy:F1}m");
                    
                    // Show VPS status
                    string vpsStatus = pose.HorizontalAccuracy < 5f ? " (VPS)" : " (GPS+IMU)";
                    UpdateStatus($"Ready{vpsStatus}");
                    
                    // Create anchor
                    CreateGeospatialAnchor();
                    yield break;
                }
                else
                {
                    UpdateStatus($"Improving accuracy... {pose.HorizontalAccuracy:F1}m");
                }
            }
            else if (earthState == EarthState.ErrorInternal)
            {
                UpdateStatus("Geospatial Error - Check API key and permissions");
                yield break;
            }
            else
            {
                UpdateStatus($"Localizing... {earthState}");
            }
            
            elapsed += 0.5f;
            yield return new WaitForSeconds(0.5f);
        }
        
        UpdateStatus("Localization timeout - Move device slowly");
    }
    
    /// <summary>
    /// Create ARGeospatialAnchor at target coordinates
    /// </summary>
    private void CreateGeospatialAnchor()
    {
        if (anchorCreated)
        {
            Debug.LogWarning("Anchor already created");
            return;
        }
        
        var pose = earthManager.CameraGeospatialPose;
        
        if (showDebugInfo)
        {
            Debug.Log($"Current Position: Lat {pose.Latitude:F6}, Lon {pose.Longitude:F6}, Alt {pose.Altitude:F2}");
            Debug.Log($"Target Position: Lat {targetLatitude:F6}, Lon {targetLongitude:F6}, Alt {targetAltitude:F2}");
            
            // Calculate distance to target
            float distance = DistanceBetweenCoordinates(pose.Latitude, pose.Longitude, targetLatitude, targetLongitude);
            Debug.Log($"Distance to target: {distance:F1}m");
        }
        
        // Create Geospatial Anchor
        // Quaternion.identity means no rotation; adjust targetHeading if needed
        Quaternion rotation = Quaternion.Euler(0, (float)targetHeading, 0);
        
        geospatialAnchor = anchorManager.AddAnchor(
            targetLatitude,
            targetLongitude,
            targetAltitude,
            rotation
        ) as ARGeospatialAnchor;
        
        if (geospatialAnchor == null)
        {
            UpdateStatus("Failed to create anchor");
            Debug.LogError("ARGeospatialAnchor creation failed");
            return;
        }
        
        anchorCreated = true;
        UpdateStatus("Anchor created - Spawning model");
        
        // Spawn initial model (American Era)
        SpawnModel(americanEraPrefab);
        
        Debug.Log($"Geospatial Anchor created at: {targetLatitude}, {targetLongitude}, {targetAltitude}");
    }
    
    /// <summary>
    /// Spawn a 3D model as child of the geospatial anchor
    /// </summary>
    private void SpawnModel(GameObject prefab)
    {
        if (geospatialAnchor == null || prefab == null)
        {
            Debug.LogWarning("Cannot spawn model - anchor or prefab is null");
            return;
        }
        
        // Destroy previous model if exists
        if (currentModel != null)
        {
            Destroy(currentModel);
        }
        
        // Instantiate new model as child of anchor
        currentModel = Instantiate(prefab, geospatialAnchor.transform);
        
        // Reset local transform (model is positioned relative to anchor)
        currentModel.transform.localPosition = Vector3.zero;
        currentModel.transform.localRotation = Quaternion.identity;
        currentModel.transform.localScale = Vector3.one; // Adjust if needed
        
        string eraName = isAmericanEra ? "American Era" : "Japanese Era";
        UpdateStatus($"Showing: {eraName}");
        
        Debug.Log($"Spawned {eraName} model at anchor");
    }
    
    /// <summary>
    /// Toggle between American and Japanese era models
    /// Call this from a UI button
    /// </summary>
    public void ToggleEra()
    {
        if (!anchorCreated)
        {
            Debug.LogWarning("Cannot toggle - anchor not created yet");
            return;
        }
        
        isAmericanEra = !isAmericanEra;
        GameObject targetPrefab = isAmericanEra ? americanEraPrefab : japaneseEraPrefab;
        SpawnModel(targetPrefab);
    }
    
    /// <summary>
    /// Update status text UI
    /// </summary>
    private void UpdateStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"[GeoAnchor] {message}");
        }
    }
    
    /// <summary>
    /// Calculate distance between two GPS coordinates (Haversine formula)
    /// </summary>
    private float DistanceBetweenCoordinates(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000; // Earth radius in meters
        
        double dLat = (lat2 - lat1) * Mathf.Deg2Rad;
        double dLon = (lon2 - lon1) * Mathf.Deg2Rad;
        
        double a = Mathf.Sin((float)(dLat / 2)) * Mathf.Sin((float)(dLat / 2)) +
                   Mathf.Cos((float)(lat1 * Mathf.Deg2Rad)) * Mathf.Cos((float)(lat2 * Mathf.Deg2Rad)) *
                   Mathf.Sin((float)(dLon / 2)) * Mathf.Sin((float)(dLon / 2));
        
        double c = 2 * Mathf.Atan2(Mathf.Sqrt((float)a), Mathf.Sqrt((float)(1 - a)));
        
        return (float)(R * c);
    }
    
    private void OnDestroy()
    {
        // Clean up
        if (currentModel != null)
        {
            Destroy(currentModel);
        }
    }
}