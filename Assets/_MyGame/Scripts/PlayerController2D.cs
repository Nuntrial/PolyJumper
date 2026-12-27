using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    private Transform spriteTransform;

    [Header("移動設定")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("地面判定")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        spriteTransform = anim.transform;
    }

    void Update()
    {
        Move();
        Jump();
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        CheckGround();
    }

    void Move()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);

        if (horizontal > 0)
            spriteTransform.localScale = new Vector3(1, 1, 1);
        else if (horizontal < 0)
            spriteTransform.localScale = new Vector3(-1, 1, 1);
    }

    void Jump()
    {
        // 接地している時のみジャンプ可能
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    void UpdateAnimation()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        // 地面にいる＆移動しているときのみRun
        anim.SetBool("isRun", Mathf.Abs(horizontal) > 0.1f && isGrounded);

        // 地面にいなければJump
        anim.SetBool("isJump", !isGrounded);
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}