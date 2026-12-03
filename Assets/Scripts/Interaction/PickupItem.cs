using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    public string GetInteractionText()
    {
        return "E - Recoger";
    }

    public void Interact(PlayerCarry playerCarry)
    {
        playerCarry.TryPickup(gameObject);
    }
}