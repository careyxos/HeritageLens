using UnityEngine;
using UnityEngine.SceneManagement;

public class OnboardingManager : MonoBehaviour
{
    // Assign this function to the OnClick event of your "Get Started" or "Finish"
    // button at the end of your onboarding process.
    public void CompleteOnboarding()
    {
        // Set a flag in PlayerPrefs to indicate that onboarding is complete.
        PlayerPrefs.SetInt("OnboardingCompleted", 1);
        PlayerPrefs.Save(); // Make sure to save the changes

        // Load the main menu scene.
        SceneManager.LoadScene("MainMenu");
    }
}