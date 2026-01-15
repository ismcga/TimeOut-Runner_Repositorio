using UnityEngine;

public class EnemigoPizzeria : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidadPatrulla = 3f;
    public float velocidadPersecucion = 5f;
    public float distanciaDeteccion = 5f;

    [Header("Sensores de Suelo")]
    public Transform detectorBorde;
    public float longitudRayoBorde = 0.5f; 
    public LayerMask capaSuelo;
    public LayerMask capaJugador;

    private Rigidbody2D rb;
    private bool moviendoDerecha = true;
    private bool persiguiendo = false;
    private Transform jugador;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) jugador = playerObj.transform;
    }

    void Update()
    {
        DetectarJugador();

        if (persiguiendo)
        {
            Perseguir();
        }
        else
        {
            Patrullar();
        }
    }

    void Patrullar()
    {
        // Movimiento constante
        rb.linearVelocity = new Vector2(moviendoDerecha ? velocidadPatrulla : -velocidadPatrulla, rb.linearVelocity.y);

        // LANZAR RAYO PARA DETECTAR EL BORDE
        // Si el rayo NO toca nada, significa que hay un vacío
        RaycastHit2D infoSuelo = Physics2D.Raycast(detectorBorde.position, Vector2.down, longitudRayoBorde, capaSuelo);

        if (infoSuelo.collider == null)
        {
            Girar();
        }
    }

    void Perseguir()
    {
        if (jugador == null) return;

        float dirX = jugador.position.x - transform.position.x;

        // Antes de movernos al perseguir, verificamos si hay suelo adelante
        RaycastHit2D infoSuelo = Physics2D.Raycast(detectorBorde.position, Vector2.down, longitudRayoBorde, capaSuelo);

        if (infoSuelo.collider != null)
        {
            rb.linearVelocity = new Vector2(Mathf.Sign(dirX) * velocidadPersecucion, rb.linearVelocity.y);

            // Girar visualmente hacia el jugador
            if (dirX > 0 && !moviendoDerecha) Girar();
            else if (dirX < 0 && moviendoDerecha) Girar();
        }
        else
        {
            // Si llega al borde persiguiendo, se detiene para no caer
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void DetectarJugador()
    {
        Vector2 direccion = moviendoDerecha ? Vector2.right : Vector2.left;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direccion, distanciaDeteccion, capaJugador);
        persiguiendo = (hit.collider != null);
    }

    void Girar()
    {
        moviendoDerecha = !moviendoDerecha;
        transform.localScale = new Vector3(-transform.localScale.x, 1, 1);

        // Pequeño truco: movemos al enemigo un poquito atrás para que no se quede trabado en el borde
        transform.position += new Vector3(moviendoDerecha ? 0.1f : -0.1f, 0, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController scriptJugador = collision.gameObject.GetComponent<PlayerController>();
            if (scriptJugador != null) scriptJugador.Morir();
        }
    }

    private void OnDrawGizmos()
    {
        if (detectorBorde != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(detectorBorde.position, Vector2.down * longitudRayoBorde);
        }
    }
}