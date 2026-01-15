using UnityEngine;

public class Ingrediente : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Buscamos al manager y le sumamos uno
            PizzaManager manager = Object.FindFirstObjectByType<PizzaManager>();
            if (manager != null)
            {
                manager.RecogerIngrediente();
                Destroy(gameObject); // El ingrediente desaparece al recogerlo
            }
        }
    }
}