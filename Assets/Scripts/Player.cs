using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player obj;
    public int lives = 3;
    public bool isGrounded = false;
    public bool isMoving = false;
    public bool isImmune = false;

    public float speed = 5f;
    public float jumpForce = 3f;
    public float movHor;
    public float immuneTimeCnt = 0f;
    public float immuneTime = 0.5f;


    public LayerMask groundlayer;
    public float radius = 0.3f;
    public float groundRayDist = 0.5f;


    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spr;

    void Awake()
    {
        obj = this;
    }

    //start is called before the first frame updates
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        movHor = Input.GetAxisRaw("Horizontal");
        isGrounded = Physics2D.CircleCast(transform.position, radius, Vector3.down, groundRayDist, groundlayer);


    }
    public void jump()
    {
        if (!isGrounded) return;

        rb.linearVelocity = Vector2.up * jumpForce;

    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movHor * speed, rb.linearVelocity.y);
    }
    void OnDestroy()
    {
        obj = null;
    }
}
