using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Ajustes")]
    public float velocidad = 8f;
    public float fuerzaSalto = 14f;
    public float distanciaRayo = 1.1f;
    public LayerMask capaSuelo;
    public int limiteSaltos = 2;

    private Rigidbody2D rb;
    private Animator anim;
    private int saltosRealizados = 0;
    private bool enSuelo;
    private bool vivo = true;
    private float inputX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (!vivo) return;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, distanciaRayo, capaSuelo);
        enSuelo = hit.collider != null;

        if (enSuelo) saltosRealizados = 0;

        inputX = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && (enSuelo || saltosRealizados < limiteSaltos))
        {
            Saltar();
        }

        if (anim != null)
        {
            anim.SetFloat("Velocidad", Mathf.Abs(inputX));
            anim.SetBool("enSuelo", enSuelo);
        }

        if (inputX != 0) transform.localScale = new Vector3(inputX > 0 ? 1 : -1, 1, 1);
    }

    void Saltar()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        saltosRealizados++;
        if (anim != null) anim.SetTrigger("Jump");
    }

    void FixedUpdate()
    {
        if (vivo) rb.linearVelocity = new Vector2(inputX * velocidad, rb.linearVelocity.y);
    }

    public void Morir()
    {
        if (vivo)
        {
            vivo = false;
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
            if (anim != null) anim.SetTrigger("Dead");
            StartCoroutine(ReiniciarNivel());
        }
    }

    IEnumerator ReiniciarNivel()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}