using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class HistoryUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject historyListPanel;
    public GameObject infoDetailPanel;

    [Header("List Panel Buttons")]
    public Button americanEraButton;
    public Button japaneseEraButton;
    public Button presentDayButton;
    public Button backButtonToMain;

    [Header("Info Detail Panel")]
    public TextMeshProUGUI infoTitleText;
    public TextMeshProUGUI infoBodyText;
    public Button backButtonToList;

    void Start()
    {
        historyListPanel.SetActive(true);
        infoDetailPanel.SetActive(false);

        americanEraButton.onClick.AddListener(() => ShowEraInfo("American"));
        japaneseEraButton.onClick.AddListener(() => ShowEraInfo("Japanese"));
        presentDayButton.onClick.AddListener(() => ShowEraInfo("Present"));
        
        backButtonToList.onClick.AddListener(ShowListPanel);
        backButtonToMain.onClick.AddListener(GoToMainMenu);
    }

    public void ShowEraInfo(string era)
    {
        historyListPanel.SetActive(false);
        infoDetailPanel.SetActive(true);

        switch (era)
        {
            case "American":
                infoTitleText.text = "Capitol: American Era";
                infoBodyText.text = "";
                break;
            case "Japanese":
                infoTitleText.text = "Capitol: Japanese Era";
                infoBodyText.text = "";
                break;
            case "Present":
                infoTitleText.text = "Capitol: Present Day";
                infoBodyText.text = "";
                break;
        }
    }

    public void ShowListPanel()
    {
        infoDetailPanel.SetActive(false);
        historyListPanel.SetActive(true);
    }

    public void GoToMainMenu()
    {
        GameManager.hasCompletedOnboarding = true;
        SceneLoader.LoadScene("MainMenu");
    }
}