using UnityEngine;
using System;

public enum InteractionType
{
    Default,
    DefaultUI,
    Interactable,
}

[RequireComponent(typeof(Collider))]
public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private InteractionType _interactionType = InteractionType.Interactable;
    public InteractionType InteractionType => _interactionType;

    public virtual void Awake()
    {
    }

    public virtual void Interact()
    {
        // Base interaction event or override in child classes
        // Debug.LogFormat("Interacted with {0}", gameObject.name);
    }

    public virtual void RaycastHover()
    {
    }

    public virtual void RaycastUnhover()
    {
    }
}