using UnityEngine;

public class GloopMovement : MonoBehaviour
{
    
    [SerializeField] private float moveSpeed = 1f;
    private BoxCollider2D _bodyCollider;
    private BoxCollider2D[] _boxColliders;
    private BoxCollider2D _groundCheckCollider;
    
    private Rigidbody2D _rb;
    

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
        _rb.linearVelocity = new Vector2(moveSpeed, _rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Gloop - Enter Trigger");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("Gloop - exit Trigger");
        moveSpeed = -moveSpeed;
        FlipFacing();
    }


    private void FlipFacing()
    {
        // The sprite faces right at scale x = 1; -1 mirrors it, edge sensor and all.
        transform.localScale = new Vector3(Mathf.Sign(moveSpeed), 1f, 1f);
    }

    public void TakeDamage()
    {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x , _rb.linearVelocity.y + 10);

    }
}