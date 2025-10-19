using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreenController : MonoBehaviour
{
    [Header("Loading Visuals")]
    public Image loadingBar;

    [Header("Settings")]
    [Tooltip("The time it takes for the loading bar to fill, in seconds.")]
    public float loadingDuration = 3.0f;

    private const string OnboardingCompletedKey = "OnboardingCompleted";

    void Start()
    {
        // Ensure loading bar is at 0 at the start
        if (loadingBar != null)
        {
            loadingBar.fillAmount = 0;
        }

        // Check if the user has completed onboarding before
        bool hasCompletedOnboarding = PlayerPrefs.GetInt(OnboardingCompletedKey, 0) == 1;

        if (hasCompletedOnboarding)
        {
            StartCoroutine(LoadSceneAsync("MainMenu"));
        }
        else
        {
            StartCoroutine(LoadSceneAsync("OnboardingScene"));
        }
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        // Start loading the scene in the background and don't activate it yet.
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float elapsedTime = 0f;

        // This loop animates the loading bar automatically over the loadingDuration.
        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // This line updates the fill amount based on the timer, which makes it move.
            if (loadingBar != null)
            {
                loadingBar.fillAmount = Mathf.Clamp01(elapsedTime / loadingDuration);
            }
            
            yield return null;
        }

        // The timer has finished. Now, we just wait for the scene to be fully loaded.
        while (operation.progress < 0.9f)
        {
            yield return null;
        }
        
        // The bar is full and the scene is loaded, now we can switch.
        operation.allowSceneActivation = true;
    }
}