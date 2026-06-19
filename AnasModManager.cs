using UnityEngine;
using UnityEngine.InputSystem; 
using System.Collections.Generic;
using TMPro;

public class AnasModeManager : MonoBehaviour
{
    [Header("Gun Setup")]
    [SerializeField] private Transform _gunPivot;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private Transform _crosshair; 
    [SerializeField] private float _sensitivity = 1.5f;
    [SerializeField] private Vector2 _pitchLimits = new Vector2(-40f, 40f);

    [Header("Hit Logic")]
    [SerializeField] private string _targetTag = "State";
    [SerializeField] private LayerMask _hitLayers = ~0; 

    [Header("Environment")]
    [SerializeField] private GameObject _uiToHide;
    [SerializeField] private GameObject _shatterEffect;
    [SerializeField] private TextMeshProUGUI _resultText;

    private List<GameObject> _statesToDestroy = new List<GameObject>();
    private bool _isAccepted;
    private bool _isActive = false;
    private float _yaw = 0f;
    private float _pitch = 0f;
     public  AudioSource sound;
     public GameObject test;
    public void ActivateAnasMode(bool isAccepted, List<GameObject> states)
    {
        test.SetActive(false);
        if (states == null || states.Count == 0) return;

        _isAccepted = isAccepted;
        _statesToDestroy = new List<GameObject>(states);
        _isActive = true;

        if (_uiToHide != null) _uiToHide.SetActive(false);
        if (_gunPivot != null) _gunPivot.gameObject.SetActive(true);
        if (_crosshair != null) _crosshair.gameObject.SetActive(true);
        if (_resultText != null) _resultText.gameObject.SetActive(false);
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        foreach (var state in _statesToDestroy)
        {
            if (state == null) continue;

            Collider2D oldCol = state.GetComponent<Collider2D>();
            if (oldCol != null) DestroyImmediate(oldCol);

            // 2. ADD 3D SPHERE
            SphereCollider newCol = state.GetComponent<SphereCollider>();
            if (newCol == null) newCol = state.AddComponent<SphereCollider>();

            if (newCol != null)
            {
                newCol.radius = 0.7f; // Slightly larger than the visual for better feel
                newCol.isTrigger = false;
            }

            // 3. TAGGING
            state.tag = _targetTag;
            
            // Clean children too just in case they have 2D colliders blocking things
            foreach (Transform child in state.transform) 
            {
                child.gameObject.tag = _targetTag;
                Collider2D childCol = child.GetComponent<Collider2D>();
                if (childCol != null) DestroyImmediate(childCol);
            }
        }
    }

    private void Update()
    {
        if (!_isActive) return;

        // Mouse Aiming
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * (_sensitivity * 0.1f);
        _yaw += mouseDelta.x;
        _pitch -= mouseDelta.y;
        _pitch = Mathf.Clamp(_pitch, _pitchLimits.x, _pitchLimits.y);

        if (_gunPivot != null)
            _gunPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);

        UpdateCrosshair();

        if (Mouse.current.leftButton.wasPressedThisFrame)
            ShootRay();
    }

    private void UpdateCrosshair()
    {
        if (_muzzlePoint == null || _crosshair == null) return;
        Ray ray = new Ray(_muzzlePoint.position, _muzzlePoint.forward);
        
        // Match the Z-depth with nodes
        float targetZ = 0f; 

        if (Mathf.Abs(ray.direction.z) > 0.001f) 
        {
            float t = (targetZ - ray.origin.z) / ray.direction.z;
            if (t > 0) _crosshair.position = ray.GetPoint(t);
        }
        _crosshair.LookAt(Camera.main.transform);
    }

    private void ShootRay()
    {
        if (_muzzlePoint == null) return;
        Ray ray = new Ray(_muzzlePoint.position, _muzzlePoint.forward);
        
        // Debug Visual Ray
        Debug.DrawRay(_muzzlePoint.position, _muzzlePoint.forward * 50f, Color.red, 0.5f);
        sound.Play();
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, _hitLayers))
        {
            Debug.Log($"[SHOOT] Hit: {hit.collider.gameObject.name}");
           

            if (hit.collider.CompareTag(_targetTag))
            {
                // Find the parent node if we hit a child
                GameObject rootState = FindStateInList(hit.collider.gameObject);
                if (rootState != null) Shatter(rootState);
            }
        }
    }

    private GameObject FindStateInList(GameObject hitObj)// the lsit to check when all states are done
    {
        Transform current = hitObj.transform;
        while (current != null)
        {
            if (_statesToDestroy.Contains(current.gameObject))
                return current.gameObject;
            current = current.parent;
        }
        return null;
    }

    private void Shatter(GameObject rootState)
    {
        if (_shatterEffect != null)
        {
            GameObject effect = Instantiate(_shatterEffect, rootState.transform.position, Quaternion.identity);
            if (effect.TryGetComponent<ParticleSystem>(out var ps))
            {
                var main = ps.main;
                main.startColor = GetObjectColor(rootState);
            }
        }

        _statesToDestroy.Remove(rootState);
        rootState.SetActive(false); 

        if (_statesToDestroy.Count == 0) ShowFinalResult();
    }

    private Color GetObjectColor(GameObject obj)
    {
        if (obj.TryGetComponent<SpriteRenderer>(out var sprite)) return sprite.color;
        var s = obj.GetComponentInChildren<SpriteRenderer>();
        return (s != null) ? s.color : Color.white;
    }

    private void ShowFinalResult()
    {
        _isActive = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (_crosshair != null) _crosshair.gameObject.SetActive(false);
        if (_gunPivot != null) _gunPivot.gameObject.SetActive(false);

        if (_resultText != null)
        {
            _resultText.gameObject.SetActive(true);
            _resultText.text = _isAccepted ? 
                "<color=green> YOU WIN!</color>" : 
                "<color=red>GAME OVER: 'anas' must be accepted</color>";
        }
    }
}