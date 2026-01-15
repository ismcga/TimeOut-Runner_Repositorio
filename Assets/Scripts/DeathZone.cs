using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verificamos si el objeto que entró en la zona tiene el Tag "Player"
        if (other.CompareTag("Player"))
        {
            // Buscamos el script PlayerController en el objeto que tocó la zona
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null)
            {
                Debug.Log("El jugador ha caído en la DeathZone.");
                player.Morir(); // Llamamos a la función de muerte y reinicio
            }
        }
    }
}
