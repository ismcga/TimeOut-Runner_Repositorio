using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuVictoria : MonoBehaviour
{
    public void JugarDeNuevo()
    {
        
        Time.timeScale = 1f;

        // Carga la escena actual desde el principio
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SalirDelJuego()
    {
        // Cierra el juego
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}