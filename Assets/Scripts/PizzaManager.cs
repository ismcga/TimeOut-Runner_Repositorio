using UnityEngine;
using System.Collections;
using TMPro;

public class PizzaManager : MonoBehaviour
{
    public static PizzaManager instance;

    [Header("Inventario")]
    public int ingredientesActuales = 0;
    public int pizzasCocinadas = 0;

    [Header("Configuración de Tiempo")]
    public float tiempoActual = 60f;
    public float tiempoRecompensaPorPizza = 25f; 
    private bool juegoTerminado = false;

    [Header("Referencias UI")]
    public TextMeshProUGUI textoIngredientes;
    public TextMeshProUGUI textoPizzas;
    public TextMeshProUGUI textoCronometro;
    public TextMeshProUGUI textoAviso;

    private PlayerController player;

    void Awake() { instance = this; }

    void Start()
    {
        player = Object.FindFirstObjectByType<PlayerController>();
        ActualizarInterfaz();
        if (textoAviso != null) textoAviso.text = "";
    }

    void Update()
    {
        if (juegoTerminado) return;

        if (tiempoActual > 0)
        {
            tiempoActual -= Time.deltaTime;
            ActualizarInterfaz();
        }
        else
        {
            tiempoActual = 0;
            ActualizarInterfaz();
            if (player != null) player.Morir();
            juegoTerminado = true;
        }
    }

    public void RecogerIngrediente()
    {
        ingredientesActuales++;
        ActualizarInterfaz();
    }

    public void CocinarPizzas()
    {
        int nuevasPizzas = ingredientesActuales / 3;
        if (nuevasPizzas > 0)
        {
            pizzasCocinadas += nuevasPizzas;
            ingredientesActuales -= nuevasPizzas * 3;

            float bono = nuevasPizzas * tiempoRecompensaPorPizza;
            tiempoActual += bono;

            MostrarAviso("¡+" + bono + " segundos!");
            ActualizarInterfaz();
        }
    }

    public void MostrarAviso(string mensaje)
    {
        if (textoAviso != null)
        {
            StopAllCoroutines();
            StartCoroutine(MostrarAvisoTemporal(mensaje));
        }
    }

    IEnumerator MostrarAvisoTemporal(string mensaje)
    {
        textoAviso.text = mensaje;
        yield return new WaitForSeconds(2f);
        textoAviso.text = "";
    }

    void ActualizarInterfaz()
    {
        if (textoIngredientes != null) textoIngredientes.text = "Ingredientes: " + ingredientesActuales;
        if (textoPizzas != null) textoPizzas.text = "Pizzas: " + pizzasCocinadas;
        if (textoCronometro != null) textoCronometro.text = "Tiempo: " + Mathf.Ceil(tiempoActual).ToString();
    }
}