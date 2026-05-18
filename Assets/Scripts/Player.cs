using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public int life = 3;
    public bool canInteract = true;
    public float horizontalSpeed = 5f;
    public float jumpingStrength = 8f;

    private Rigidbody2D rb;
    private bool isGrounded;
    
    public LayerMask floorLayer; 
    public Transform groundCheck;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.freezeRotation = true; 
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * horizontalSpeed, rb.linearVelocity.y);
        
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, floorLayer);
        
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingStrength);
        }
    }
    
    public IEnumerator StartInteractCooldown()
    {
        canInteract = false;
        yield return new WaitForSeconds(0.25f); 
        canInteract = true;
    }
}