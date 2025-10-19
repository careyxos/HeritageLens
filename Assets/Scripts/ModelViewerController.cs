using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ModelViewerController : MonoBehaviour
{
    [Header("Models")]
    public List<GameObject> allModels;

    [Header("Movement Settings")]
    public float rotateSpeed = 0.1f;
    public float panSpeed = 0.002f;
    public float zoomSpeed = 0.002f;

    // --- Private Variables ---
    private Transform activeModelTransform;
    private Vector3 initialModelPosition;
    private Quaternion initialModelRotation;
    private Vector3 initialModelScale;
    private Camera mainCamera;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Start()
    {
        mainCamera = Camera.main;

        // Find and activate the correct model from GameManager
        string selectedModel = GameManager.selectedModelName;
        if (!string.IsNullOrEmpty(selectedModel))
        {
            foreach (GameObject model in allModels)
            {
                if (model.name == selectedModel)
                {
                    model.SetActive(true);
                    activeModelTransform = model.transform;
                }
                else
                {
                    model.SetActive(false);
                }
            }
        }

        // Fallback if no model is selected or found
        if (activeModelTransform == null && allModels.Count > 0)
        {
            allModels[0].SetActive(true);
            activeModelTransform = allModels[0].transform;
        }

        if (activeModelTransform != null)
        {
            // Place the model on a flat surface
            activeModelTransform.rotation = Quaternion.identity;
            activeModelTransform.position = Vector3.zero;

            // Store this new "upright" transform as the initial state for the reset button
            initialModelPosition = activeModelTransform.position;
            initialModelRotation = activeModelTransform.rotation;
            initialModelScale = activeModelTransform.localScale;
        }
    }

    void Update()
    {
        if (activeModelTransform == null) return;

        var activeTouches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;

        // --- Single Touch for Rotation ---
        if (activeTouches.Count == 1)
        {
            var touch = activeTouches[0];
            
            // This check prevents the model from moving if you are touching a button.
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.touchId))
            {
                return; // Stop processing this touch
            }

            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                Vector2 delta = touch.delta;
                activeModelTransform.Rotate(Vector3.up, -delta.x * rotateSpeed, Space.World);
                activeModelTransform.Rotate(Vector3.right, delta.y * rotateSpeed, Space.World);
            }
        }

        // --- Two Touches for Panning and Zooming ---
        if (activeTouches.Count == 2)
        {
            var touchZero = activeTouches[0];
            var touchOne = activeTouches[1];
            
            // Check if either finger is over the UI
            if (EventSystem.current != null && (EventSystem.current.IsPointerOverGameObject(touchZero.touchId) || EventSystem.current.IsPointerOverGameObject(touchOne.touchId)))
            {
                return; // Stop processing
            }

            // Panning, Zooming, etc.
            Vector2 touchZeroPrevPos = touchZero.screenPosition - touchZero.delta;
            Vector2 touchOnePrevPos = touchOne.screenPosition - touchOne.delta;
            Vector2 prevMidpoint = (touchZeroPrevPos + touchOnePrevPos) / 2;
            Vector2 currentMidpoint = (touchZero.screenPosition + touchOne.screenPosition) / 2;
            Vector3 offset = mainCamera.ScreenToWorldPoint(new Vector3(currentMidpoint.x, currentMidpoint.y, mainCamera.nearClipPlane + 10)) -
                             mainCamera.ScreenToWorldPoint(new Vector3(prevMidpoint.x, prevMidpoint.y, mainCamera.nearClipPlane + 10));
            activeModelTransform.position += offset;
            float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float currentMagnitude = (touchZero.screenPosition - touchOne.screenPosition).magnitude;
            float difference = currentMagnitude - prevMagnitude;
            activeModelTransform.localScale += Vector3.one * difference * zoomSpeed;
        }
    }

    public void ResetModel()
    {
        if (activeModelTransform != null)
        {
            activeModelTransform.position = initialModelPosition;
            activeModelTransform.rotation = initialModelRotation;
            activeModelTransform.localScale = initialModelScale;
        }
    }

    public void GoToModelSelection()
    {
        SceneManager.LoadScene("MainMenu");
    }
}