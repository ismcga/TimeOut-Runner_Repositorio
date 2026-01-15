using UnityEngine;

public class HornoPizzeria : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (PizzaManager.instance.ingredientesActuales >= 3)
                PizzaManager.instance.CocinarPizzas();
            else
                PizzaManager.instance.MostrarAviso("¡Necesitas 3 ingredientes!");
        }
    }
}