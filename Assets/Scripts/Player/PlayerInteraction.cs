using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InteractionDetector detector;
    [SerializeField] private PlayerCarry playerCarry;
    [SerializeField] private TMP_Text interactionText;
    [SerializeField] private InputActionReference interactAction;

    private void Awake()
    {
        playerCarry = GetComponent<PlayerCarry>();
    }

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.Disable();
    }

    private void Update()
    {
        IInteractable target = detector.CurrentTarget;

        if (target != null)
        {
            interactionText.text = target.GetInteractionText();
            interactionText.gameObject.SetActive(true);
        }
        else if (playerCarry.IsCarrying)
        {
            interactionText.text = "E - Soltar";
            interactionText.gameObject.SetActive(true);
        }
        else
        {
            interactionText.gameObject.SetActive(false);
        }

        if (interactAction.action.WasPressedThisFrame())
        {
            if (target != null)
            {
                target.Interact(playerCarry);
            }
            else if (playerCarry.IsCarrying)
            {
                playerCarry.Drop();
            }
        }
    }
}