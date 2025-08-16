using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Collider2D))]
public class playerController : MonoBehaviour
{
    [SerializeField] private float groundCheckRadius = 0.05f;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Collider2D col;
    private groundCheck groundcheck;
    private Animator anim;
    public bool poweredUp = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        groundcheck = new groundCheck(col, LayerMask.GetMask("ground"), groundCheckRadius);
    }

    // Update is called once per frame
    void Update()
    {
        float hValue = Input.GetAxisRaw("Horizontal");
        spriteFlip(hValue);
        rb.linearVelocityX = hValue * 6f;
        groundcheck.CheckIsGrounded();
        AnimatorStateInfo currentState = anim.GetCurrentAnimatorStateInfo(0);

        if(Input.GetButtonDown("Fire1") && (!poweredUp))
        {
            anim.SetTrigger("shoot");
        }

        if (Input.GetButtonDown("Fire1") && (poweredUp))
        {
            anim.SetTrigger("shootPUp");
        }
    

        if (Input.GetButtonDown("Jump") && groundcheck.grounded)
        {
            rb.AddForce(Vector2.up * 10f, ForceMode2D.Impulse);
        }

        anim.SetFloat("hValue", Mathf.Abs(hValue));
        anim.SetBool("grounded", groundcheck.grounded);
        anim.SetBool("poweredUp", poweredUp);
        
    }
    void spriteFlip(float hValue)
    {
        if (hValue > 0)
        {
            sr.flipX = true;
        }
        else if (hValue < 0)
        {
            sr.flipX = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("energyPickUp"))
        {
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("powerUp"))
        {
            poweredUp = true;
            Destroy(other.gameObject);
        }
    }
}
