using UnityEngine;
using System.Collections.Generic;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private float _interactionRange = 3.5f;
    [SerializeField] private LayerMask _interactionLayer;
    private Crosshair _crosshair;
    private Camera _mainCamera;
    private Interactable _currentInteractable;
    private bool _isInteractCheckActive = true;

    private void Awake()
    {
        _crosshair = Crosshair.Instance;
    }

    private void Start()
    {
        _mainCamera = Camera.main;
        
        if (_crosshair != null)
        {
            _crosshair.ApplyDefaultCrosshair();
        }
    }

    private void OnEnable()
    {
        PlayerInputs.OnInteractPressed += HandleInteractionInputEvent;
    }

    private void OnDisable()
    {
        PlayerInputs.OnInteractPressed -= HandleInteractionInputEvent;
    }

    private void Update()
    {
        // Only run the raycast check when on foot and inventory is closed
        if (_isInteractCheckActive)
        {
            CheckForInteractable();
        }
    }

    private void HandleInventoryStateChanged(bool isOpen)
    {
        if (isOpen)
        {
            _isInteractCheckActive = false;
            SetCrosshairVisible(true);
            ClearCurrentInteractable();
            ApplyCrosshairForType(InteractionType.DefaultUI);
        }
        else
        {

        }
    }

    private void HandleInteractionInputEvent()
    {
        if (_currentInteractable != null)
        {
            _currentInteractable.Interact();
        }
    }

    private void SetCrosshairVisible(bool visible)
    {
        if (_crosshair != null)
        {
            _crosshair.SetVisible(visible);
        }
    }

    private void CheckForInteractable()
    {
        Ray ray = _mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        
        if (Physics.Raycast(ray, out RaycastHit hit, _interactionRange, _interactionLayer))
        {
            Interactable hitInteractable = hit.collider.GetComponentInParent<Interactable>();

            if (hitInteractable != null)
            {
                if (_currentInteractable != hitInteractable)
                {
                    ClearCurrentInteractable();
                    _currentInteractable = hitInteractable;
                    _currentInteractable.RaycastHover(); 
                }

                // Pass the crosshair data from the interactable
                ApplyCrosshairForType(_currentInteractable.InteractionType);
                return;
            }
        }

        ClearCurrentInteractable();
        ApplyDefaultCrosshair();
    }

    private void ApplyCrosshairForType(InteractionType type)
    {
        if (_crosshair != null)
        {
            _crosshair.ApplyCrosshairForType(type);
        }
    }

    private void ApplyDefaultCrosshair()
    {
        if (_crosshair != null)
        {
            _crosshair.ApplyDefaultCrosshair();
        }
    }

    private void ClearCurrentInteractable()
    {
        if (_currentInteractable != null)
        {
            _currentInteractable.RaycastUnhover();
            _currentInteractable = null;
        }
    }
}