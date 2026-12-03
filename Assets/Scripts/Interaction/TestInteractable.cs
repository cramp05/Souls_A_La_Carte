using UnityEngine;

public class TestInteractable : MonoBehaviour, IInteractable
{
    public string GetInteractionText()
    {
        return "Interactuar";
    }

    public void Interact(PlayerCarry playerCarry)
    {
        Debug.Log("Francis ha interactuado con " + gameObject.name);
    }
}