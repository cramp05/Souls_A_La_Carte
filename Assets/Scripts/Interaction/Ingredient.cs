using UnityEngine;

public class Ingredient : MonoBehaviour
{
    [SerializeField] private string ingredientName = "Alma";

    public string IngredientName => ingredientName;
}
