using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public sealed class PlantPlacementManager : MonoBehaviour
{
    public GameObject[] flowers;
    public string[] fruitNames = { "Cherries", "Banana", "Orange", "Pineapple", "Watermelon" };
    public XROrigin sessionOrigin;
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();
    private int _selectedFlowerIndex = 0;

    private void OnEnable() => EnhancedTouchSupport.Enable();
    private void OnDisable() => EnhancedTouchSupport.Disable();

    private void Update()
    {
        Vector2 inputPosition;

        if (Touch.activeTouches.Count > 0)
        {
            Touch touch = Touch.activeTouches[0];
            if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began) return;
            inputPosition = touch.screenPosition;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            inputPosition = Mouse.current.position.ReadValue();
        }
        else return;

        if (raycastManager.Raycast(inputPosition, Hits, TrackableType.PlaneWithinPolygon))
            PlacePlant(Hits[0].pose);
    }

    private void PlacePlant(Pose hitPose)
    {
        GameObject spawned = Instantiate(flowers[_selectedFlowerIndex], hitPose.position, hitPose.rotation);
        if (!spawned.TryGetComponent<ARAnchor>(out _))
            spawned.AddComponent<ARAnchor>();

        if (NutritionPopupManager.Instance == null)
        {
            Debug.LogError("NutritionPopupManager.Instance is null. Ensure the GameObject is active in the hierarchy.");
            return;
        }

        NutritionPopupManager.Instance.Show(fruitNames[_selectedFlowerIndex]);
    }

    public void SelectFlower(int index)
    {
        if (index < 0 || index >= flowers.Length) return;
        _selectedFlowerIndex = index;
    }

    public void TogglePlaneDetection(bool isEnabled)
    {
        planeManager.enabled = isEnabled;
        foreach (ARPlane plane in planeManager.trackables)
            plane.gameObject.SetActive(isEnabled);
    }
}