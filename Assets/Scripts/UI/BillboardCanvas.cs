using UnityEngine;

public class BillboardCanvas : MonoBehaviour
{
    private Camera _mainCamera;

    void Start()
    {
        // Cache the main camera for better performance
        _mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (_mainCamera == null) return;

        // Aligns the Canvas parallel to the camera's view plane (ideal for health bars/floating text)
        transform.rotation = _mainCamera.transform.rotation;
    }
}