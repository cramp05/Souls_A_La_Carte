using UnityEngine;

public class KitchenStation : MonoBehaviour, IInteractable
{
    [SerializeField] private string stationName = "FoodLicker";

    public string GetInteractionText()
    {
        return "E - Usar " + stationName;
    }

    public void Interact(PlayerCarry playerCarry)
    {
        if (!playerCarry.IsCarrying)
        {
            Debug.Log("Necesitas llevar un ingrediente.");
            return;
        }

        Ingredient ingredient =
            playerCarry.GetCarriedObject().GetComponent<Ingredient>();

        if (ingredient == null)
        {
            Debug.Log("El objeto no es un ingrediente.");
            return;
        }

        Debug.Log("El FoodLicker está cocinando: " +
                  ingredient.IngredientName);
    }
}
