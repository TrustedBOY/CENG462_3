using UnityEngine;

public class GloopMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private float knockbackPauseDuration = 1f;
    
    private float _stopTimer = 0f;
    
    private BoxCollider2D _bodyCollider;
    private BoxCollider2D[] _boxColliders;
    private BoxCollider2D _groundCheckCollider;
    
    private Rigidbody2D _rb;

    private bool _isStopped = false;

    private void Awake()
    {
        // Set RigidBody
        _rb = GetComponent<Rigidbody2D>();

        // Set Colliders
        _boxColliders = GetComponents<BoxCollider2D>();
        _bodyCollider = _boxColliders[0];
        _groundCheckCollider = _boxColliders[1];
        
        // Set Masks
    }

    private void Update()
    {
        if (_stopTimer > 0f)
        {
            _stopTimer -= Time.deltaTime;
        }
        
    }

    private void FixedUpdate()
    {
        _isStopped = _stopTimer > 0f;
        float x = _isStopped ? 0f : moveSpeed;
        _rb.linearVelocity = new Vector2(x, _rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Gloop - Enter Trigger");
    }

    private void OnTriggerExit2D(Collider2D other)
    {

        if (_isStopped) return;
        
        Debug.Log("Gloop - exit Trigger");
        moveSpeed = -moveSpeed;
        FlipFacing();
    }


    private void FlipFacing()
    {
        // The sprite faces right at scale x = 1; -1 mirrors it, edge sensor and all.
        transform.localScale = new Vector3(Mathf.Sign(moveSpeed), 1f, 1f);
    }   

    public void Hit()
    {
        _stopTimer = knockbackPauseDuration ;
            _rb.linearVelocity = new Vector2( 0 , jumpForce);

    }
}