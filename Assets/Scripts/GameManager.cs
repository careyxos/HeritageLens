using UnityEngine;
// We need System.Linq for some of the advanced array functions
using System.Linq;

public class GameManager : MonoBehaviour
{
    // --- Your existing variables ---
    public static GameManager instance;
    public static string selectedModelName;
    public static bool hasCompletedOnboarding = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // --- NEW CODE ---
            // We call the new function here, only once when the app starts.
            SetMaxRefreshRate();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- NEW FUNCTION STARTS HERE ---
    void SetMaxRefreshRate()
    {
        // Get an array of all unique refresh rates the device screen supports.
        // Screen.resolutions can list the same rate multiple times for different resolutions.
        var refreshRates = Screen.resolutions.Select(res => res.refreshRateRatio).Distinct().ToArray();
        
        // Find the highest available refresh rate from that array.
        // We start with 60 as a safe default.
        int maxRefreshRate = 60; 
        foreach (var rate in refreshRates)
        {
            // We round the value in case it's something like 119.98
            int roundedRate = Mathf.RoundToInt((float)rate.value);
            if (roundedRate > maxRefreshRate)
            {
                maxRefreshRate = roundedRate;
            }
        }

        // Set the target frame rate for the application.
        // This tells the phone "if you can, please run at this speed".
        Application.targetFrameRate = maxRefreshRate;
        Debug.Log("Set target frame rate to: " + maxRefreshRate + "Hz");
    }
    // --- NEW FUNCTION ENDS HERE ---
}