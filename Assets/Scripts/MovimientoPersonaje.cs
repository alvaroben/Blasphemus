using UnityEngine;
using TMPro; // NUEVO: para usar TextMeshPro

public class MovimientoPersonaje : MonoBehaviour
{
    [Header("Movimiento")]
    public float Speed = 5f;
    public float fuerzaSalto = 8f;

    [Header("Detección de suelo")]
    public Transform chequeoSuelo;
    public float radioChequeo = 0.2f;
    public LayerMask capaSuelo;

    [Header("Contador")]
    public TextMeshProUGUI contadorTexto; // arrastra aquí ContadorJuego

    private int beadMarked = 0, beadGold = 0, chalice = 0;

    private Rigidbody2D rb;
    private Animator anim;
    private bool OnGround;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        ActualizarContador(); // muestra los ceros al inicio
    }

    void Update()
    {
        float ejeX = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(ejeX * Speed, rb.linearVelocity.y);

        OnGround = Physics2D.OverlapCircle(chequeoSuelo.position, radioChequeo, capaSuelo);

        if (Input.GetKeyDown(KeyCode.Space) && OnGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }

        anim.SetFloat("Speed", Mathf.Abs(ejeX));
        anim.SetBool("OnGround", OnGround);

        if (ejeX != 0)
            transform.localScale = new Vector3(Mathf.Sign(ejeX), 1, 1);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Collectible"))
        {
            Collectible c = other.GetComponent<Collectible>();
            if (c != null)
            {
                switch (c.tipo)
                {
                    case "BeadMarked": beadMarked++; break;
                    case "BeadGold":   beadGold++;   break;
                    case "Chalice":    chalice++;    break;
                }
            }
            Destroy(other.gameObject); // destruye el objeto recogido
            ActualizarContador();
        }
    }

    void ActualizarContador()
    {
        contadorTexto.text = "BeadMarked: " + beadMarked +
                             " | BeadGold: " + beadGold +
                             " | Chalice: " + chalice;
    }
}