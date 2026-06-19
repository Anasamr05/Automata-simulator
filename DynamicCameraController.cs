using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using System.Collections.Generic;

public class DynamicCameraController : MonoBehaviour
{
    [Header("Manual Control Settings")]
    [SerializeField] private float _panSpeed = 15f;
    [SerializeField] private float _zoomSpeed = 10f;
    [SerializeField] private float _minZoom = 2f;
    [SerializeField] private float _maxZoom = 50f;

    [Header("Auto-Fit Settings")]
    [SerializeField] private float _cameraPadding = 2f;

    private Camera _cam;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
    }

    public void InitialFit(Dictionary<GameObject, Vector3> positions)
    {
        if (positions.Count == 0) return;

        float minX = positions.Values.Min(p => p.x);
        float maxX = positions.Values.Max(p => p.x);
        float minY = positions.Values.Min(p => p.y);
        float maxY = positions.Values.Max(p => p.y);

        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, -10f);
        transform.position = center;

        float requiredSize = Mathf.Max((maxX - minX) / 2f, (maxY - minY) / 2f) + _cameraPadding;
        _cam.orthographicSize = Mathf.Clamp(requiredSize, _minZoom, _maxZoom);
    }

    private void Update()
    {
        HandleManualInput();
    }

    private void HandleManualInput()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (keyboard == null || mouse == null) return;

        // 1. Panning (Arrows)
        Vector3 move = Vector3.zero;

        if (keyboard.leftArrowKey.isPressed)  move.x = -1;
        if (keyboard.rightArrowKey.isPressed) move.x = 1;
        if (keyboard.upArrowKey.isPressed)    move.y = 1;
        if (keyboard.downArrowKey.isPressed)  move.y = -1;

        transform.Translate(move * _panSpeed * Time.deltaTime, Space.World);

        // 2. Zooming (Closer/Further)
        float zoomDelta = 0;

        // Zoom with =/+ and -/_ keys
        if (keyboard.equalsKey.isPressed) zoomDelta = -1; 
        if (keyboard.minusKey.isPressed)  zoomDelta = 1;

        // Zoom with Mouse Scroll Wheel
        float scroll = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.1f)
        {
            // Scroll usually returns large values (like 120), so we normalize it
            zoomDelta -= (scroll / 120f); 
        }

        if (Mathf.Abs(zoomDelta) > 0.01f)
        {
            _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize + zoomDelta * _zoomSpeed * Time.deltaTime, _minZoom, _maxZoom);
        }
    }
}