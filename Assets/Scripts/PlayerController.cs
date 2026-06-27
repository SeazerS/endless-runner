using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 12f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.12f;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private Vector2 touchStartPos;
    public float minSwipeDist = 50f; // dokunmatik swipe eþiði
    

    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.freezeRotation = true;
        Application.targetFrameRate = 60;

        anim.SetBool("isRunning", true);
        anim.SetBool("isJumping", false); // ? bunu ekle
        anim.Play("H_M_RUN", 0, 0f);
    }

    void FixedUpdate()
    {
        //Auto Sprint
        rb.velocity = new Vector2(speed, rb.velocity.y);

        // ground check
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        anim.SetBool("isRunning", true);
        anim.SetBool("isJumping", !isGrounded);
   
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            Jump();
        HandleTouch();
    }

    public void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    void HandleTouch()
    {
        if (Input.touchCount == 0) return;

        Touch t = Input.GetTouch(0);
        if (t.phase == TouchPhase.Began)
            touchStartPos = t.position;
        else if (t.phase == TouchPhase.Ended)
        {
            Vector2 delta = t.position - touchStartPos;
            if (Mathf.Abs(delta.y) > minSwipeDist && delta.y > 0 && isGrounded)
            {
                Jump(); //swipe
            }
            else if (Mathf.Abs(delta.x) < 10f && t.tapCount == 1 && isGrounded)
            {
                // Jump();
            }
        }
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
