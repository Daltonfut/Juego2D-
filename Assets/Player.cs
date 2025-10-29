using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class jugador : MonoBehaviour
{
    [Header("Movimiento")]
    private float movimientoX;
    public float velocidad = 2f;
    private Rigidbody2D rb2d;

    [Header("Salto")]
    public float fuerzaSalto = 5f;

    [Header("CompruebaSuelo")]
    private bool estaEnSuelo;
    public LayerMask layerSuelo;
    public float radioEsferaTocaSuelo = 0.1f;
    public Transform compruebaSuelo;

     void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }
    void Update()
    {

        rb2d.linearVelocity = new Vector2(movimientoX * velocidad, rb2d.linearVelocity.y);
    }
    private void FixedUpdate()
    {
        estaEnSuelo = Physics2D.OverlapCircle(compruebaSuelo.position, radioEsferaTocaSuelo, layerSuelo);
    }

    private void OnMove(InputValue inputMovimiento)
    {
       
        movimientoX = inputMovimiento.Get<Vector2>().x;

       
        if (movimientoX != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(movimientoX), 1, 1);
        }
    }
    private void OnJump(InputValue inputSalto)
    {
        
        if (estaEnSuelo)
        {
            Debug.Log("Salto");

            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, fuerzaSalto);
        }
    }
    private void OnDrawGizmos()
    {
        if (compruebaSuelo != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(compruebaSuelo.position, radioEsferaTocaSuelo);
        }
            
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("enemigo"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}



