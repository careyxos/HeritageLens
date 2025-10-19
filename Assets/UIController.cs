using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private GeoAnchorSpawner geoSpawner;
    [SerializeField] private Button toggleButton;
    
    private void Start()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(OnToggleClick);
        }
    }
    
    private void OnToggleClick()
    {
        geoSpawner?.ToggleEra();
    }
}
