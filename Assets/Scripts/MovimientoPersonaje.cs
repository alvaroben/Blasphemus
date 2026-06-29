using UnityEngine;

public class MovimientoPersonaje : MonoBehaviour
{
    [Header("Movimiento")]
    public float Speed = 5f;
    public float fuerzaSalto = 8f;

    [Header("Detección de suelo")]
    public Transform chequeoSuelo;
    public float radioChequeo = 0.2f;
    public LayerMask capaSuelo;

    private Rigidbody2D rb;
    private Animator anim;        // NUEVO
    private bool OnGround;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();   // NUEVO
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

        // --- NUEVO: avisar al Animator ---
        anim.SetFloat("Speed", Mathf.Abs(ejeX));
        anim.SetBool("OnGround", OnGround);

        // Opcional: voltear el sprite según la dirección
        if (ejeX != 0)
            transform.localScale = new Vector3(Mathf.Sign(ejeX), 1, 1);
    }
}