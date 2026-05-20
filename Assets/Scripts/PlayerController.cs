using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public int life = 3;
    public bool canInteract = true;
    public float horizontalSpeed = 5f;
    public float jumpingStrength = 8f;

    private Rigidbody2D _rb;
    private bool _isGrounded;
    
    public LayerMask floorLayer; 
    public Transform groundCheck;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        _rb.freezeRotation = true; 
    }

    void Update()
    {
        Move();
    }
    
    private bool _isTraveling;
    
    void Move()
    {
        if (_isTraveling) return;
        float moveInput = Input.GetAxisRaw("Horizontal");
        _rb.linearVelocity = new Vector2(moveInput * horizontalSpeed, _rb.linearVelocity.y);
        
        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, floorLayer);
        
        if (_isGrounded && Input.GetButtonDown("Jump"))
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpingStrength);
        }
    }
    
    public void TravelThroughWire(Transform[] points, float speed, bool reverseTravel)
    {
        if (!_isTraveling)
        {
            StartCoroutine(WireMovementRoutine(points, speed, reverseTravel));
        }
    }
    
    private IEnumerator WireMovementRoutine(Transform[] points, float speed, bool reverseTravel)
    {
        _isTraveling = true;
        _rb.simulated = false; 
        
        GridCamera cam = Object.FindAnyObjectByType<GridCamera>();
        if (cam != null) cam.SetFollowingPlayer(true);

        if (reverseTravel)
        {
            for (int i = points.Length - 1; i >= 0; i--)
            {
                Transform point = points[i];
                while (Vector2.Distance(transform.position, point.position) > 0.5f)
                {
                    transform.position = Vector2.MoveTowards(transform.position, point.position, speed * Time.deltaTime);
                    yield return null;
                }
                transform.position = point.position;
            }
        }
        else
        {
            foreach (Transform point in points)
            {
                while (Vector2.Distance(transform.position, point.position) > 0.05f)
                {
                    transform.position = Vector2.MoveTowards(transform.position, point.position, speed * Time.deltaTime);
                    yield return null;
                }
                transform.position = point.position;
            }
        }
        _rb.simulated = true;
        _isTraveling = false;
        
        if (cam != null) cam.SetFollowingPlayer(false);
        StartCoroutine(StartInteractCooldown());
    }
    
    public IEnumerator StartInteractCooldown()
    {
        canInteract = false;
        yield return new WaitForSeconds(0.25f); 
        canInteract = true;
    }
}