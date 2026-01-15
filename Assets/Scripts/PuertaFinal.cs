using UnityEngine;

public class PuertaFinal : MonoBehaviour
{
    public int pizzasRequeridas = 5;
    public GameObject panelVictoria;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (PizzaManager.instance.pizzasCocinadas >= pizzasRequeridas)
            {
                if (panelVictoria != null) panelVictoria.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                PizzaManager.instance.MostrarAviso("Faltan " + (pizzasRequeridas - PizzaManager.instance.pizzasCocinadas) + " pizzas");
            }
        }
    }
}