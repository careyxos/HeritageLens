using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ARUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject instructionPanel;
    public GameObject eraSelectionPanel;
    public GameObject infoPanel;
    public Button toggleEraButton;

    [Header("Info Panel Content")]
    public TextMeshProUGUI infoTitle;
    public TextMeshProUGUI infoBody;
    public Image infoImage;

    [Header("Debug")]
    public GameObject statsPanel;
    public TextMeshProUGUI fpsText;
    public TextMeshProUGUI memoryText;

    private float deltaTime = 0.0f;
    private int tapCount = 0;
    private float tapTimer = 0f;
    private const float TAP_WINDOW = 0.5f;

    void Start()
    {
        // Initial UI state
        instructionPanel.SetActive(true);
        eraSelectionPanel.SetActive(false);
        infoPanel.SetActive(false);
        statsPanel.SetActive(false);
        toggleEraButton.gameObject.SetActive(true);
    }

    void Update()
    {
        UpdateStats();
        // HandleDebugToggle(); // THIS LINE IS NOW DISABLED
    }

    private void UpdateStats()
    {
        if (statsPanel.activeSelf)
        {
            // FPS calculation
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            float fps = 1.0f / deltaTime;
            fpsText.text = string.Format("FPS: {0:0.}", fps);

            // Memory usage
            long memory = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576; // in MB
            memoryText.text = $"MEM: {memory} MB";
        }
    }

    private void HandleDebugToggle()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Check if tap is in the top-left corner
            if (Input.mousePosition.x < Screen.width * 0.1f && Input.mousePosition.y > Screen.height * 0.9f)
            {
                tapTimer = TAP_WINDOW;
                tapCount++;

                if (tapCount >= 5) // 5 taps to toggle
                {
                    ToggleStatsPanel();
                    tapCount = 0;
                }
            }
        }

        if (tapTimer > 0)
        {
            tapTimer -= Time.deltaTime;
            if (tapTimer <= 0)
            {
                tapCount = 0; // Reset tap count if time window expires
            }
        }
    }

    public void ToggleStatsPanel()
    {
        if (statsPanel != null)
        {
            statsPanel.SetActive(!statsPanel.activeSelf);
        }
    }

    public void ShowEraSelection()
    {
        instructionPanel.SetActive(false);
        eraSelectionPanel.SetActive(true);
    }

    public void ShowInfoPanel(string title, string body, Sprite image)
    {
        infoTitle.text = title;
        infoBody.text = body;
        infoImage.sprite = image;
        infoPanel.SetActive(true);
    }

    public void HideInfoPanel()
    {
        infoPanel.SetActive(false);
    }

    public void FinishOnboarding()
    {
        GameManager.hasCompletedOnboarding = true;
        SceneLoader.LoadScene("MainMenu");
    }
}