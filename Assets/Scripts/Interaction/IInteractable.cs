using UnityEngine;

public interface IInteractable
{
    string GetInteractionText();
    void Interact(PlayerCarry playerCarry);
}
