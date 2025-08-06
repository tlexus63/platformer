using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _jumpForce;
    [SerializeField] private Transform feetPosition;
    [SerializeField] private LayerMask groundLayer;
    private Animator animator;
    private float HorizontalMove;
    private bool isFacingRight = true;
    private bool isGrounded;
    private float checkRadius = 0.2f;

    private Rigidbody2D _rb;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(feetPosition.position, checkRadius, groundLayer);

        if (isGrounded == true && Input.GetKey(KeyCode.Space))
        {
            _rb.velocity = Vector2.up * _jumpForce;
            animator.SetBool("Jumping", true);
        }
        if (isGrounded && !Input.GetKey(KeyCode.Space))
        {
            animator.SetBool("Jumping", false);
        }

    }

    private void FixedUpdate()
    {
        HorizontalMove = Input.GetAxis("Horizontal");
        animator.SetFloat("HorizontalMove", Mathf.Abs(HorizontalMove));

        _rb.velocity = new Vector2(HorizontalMove * _speed, _rb.velocity.y);

        if (!isFacingRight && HorizontalMove > 0)
        {
            Flip();
        }
        else if (isFacingRight && HorizontalMove < 0)
        {
            Flip();
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
