using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject onboardingPanel;
    public GameObject mainMenuPanel;
    public GameObject modelSelectionPanel;

    [Header("Onboarding Pages")]
    public GameObject onboardingPage1;
    public GameObject onboardingPage2;

    [Header("Onboarding Buttons")]
    public Button nextButton;
    public Button skipButton;
    public Button getStartedButton;

    [Header("Main Menu Buttons")]
    public Button launchARButton;
    public Button historyButton;
    public Button view3DButton;

    [Header("Model Selection Buttons")]
    public Button americanEraButton;
    public Button japaneseEraButton;
    public Button presentDayButton;
    public Button modelSelectBackButton;

    void Start()
    {
        if (GameManager.hasCompletedOnboarding)
        {
            onboardingPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
            modelSelectionPanel.SetActive(false);
        }
        else
        {
            onboardingPanel.SetActive(true);
            mainMenuPanel.SetActive(false);
            modelSelectionPanel.SetActive(false);
            onboardingPage1.SetActive(true);
            onboardingPage2.SetActive(false);
        }

        nextButton.onClick.AddListener(ShowOnboardingPage2);

        skipButton.onClick.AddListener(FinishOnboarding);
        getStartedButton.onClick.AddListener(FinishOnboarding);

        modelSelectBackButton.onClick.AddListener(ShowMainMenuPanel);

        launchARButton.onClick.AddListener(LaunchARScene);
        historyButton.onClick.AddListener(LaunchHistoryScene);
        view3DButton.onClick.AddListener(ShowModelSelectionMenu);

        americanEraButton.onClick.AddListener(() => SelectModelAndLoadViewer("AmericanEraModel"));
        japaneseEraButton.onClick.AddListener(() => SelectModelAndLoadViewer("JapaneseEraModel"));
        presentDayButton.onClick.AddListener(() => SelectModelAndLoadViewer("PresentDayModel"));
    }

    public void ShowOnboardingPage2()
    {
        onboardingPage1.SetActive(false);
        onboardingPage2.SetActive(true);
    }

    public void ShowMainMenuPanel()
    {
        modelSelectionPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void FinishOnboarding()
    {
        GameManager.hasCompletedOnboarding = true;
        SceneLoader.LoadScene("MainMenu");
    }

    public void ShowModelSelectionMenu()
    {
        mainMenuPanel.SetActive(false);
        modelSelectionPanel.SetActive(true);
    }

    public void LaunchARScene()
    {
        SceneManager.LoadScene("ARScene");
    }



    public void LaunchHistoryScene()
    {
        SceneManager.LoadScene("HistoryScene");
    }

    public void SelectModelAndLoadViewer(string modelName)
    {
        GameManager.selectedModelName = modelName;
        SceneManager.LoadScene("ModelViewerScene");
    }
}