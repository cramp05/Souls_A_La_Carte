using UnityEngine;
using System.Collections.Generic;

public class InteractionDetector : MonoBehaviour
{
    private readonly List<IInteractable> nearbyObjects = new();

    public IInteractable CurrentTarget { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root == transform.root)
            return;

        IInteractable interactable =
            other.GetComponentInParent<IInteractable>();

        if (interactable != null &&
            !nearbyObjects.Contains(interactable))
        {
            nearbyObjects.Add(interactable);
            UpdateTarget();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        IInteractable interactable =
            other.GetComponentInParent<IInteractable>();

        if (interactable != null)
        {
            nearbyObjects.Remove(interactable);
            UpdateTarget();
        }
    }

    private void Update()
    {
        UpdateTarget();
    }

    private void UpdateTarget()
    {
        nearbyObjects.RemoveAll(item =>
            item == null ||
            ((MonoBehaviour)item).transform.root == transform.root
        );

        CurrentTarget = null;
        float closestDistance = Mathf.Infinity;

        foreach (IInteractable item in nearbyObjects)
        {
            float distance = Vector3.Distance(
                transform.position,
                ((MonoBehaviour)item).transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                CurrentTarget = item;
            }
        }
    }
}
