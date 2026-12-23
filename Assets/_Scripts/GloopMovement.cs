using System;
using UnityEngine;

public class GloopMovement : MonoBehaviour
{
    [Header("Master")]
    [SerializeField] private bool isMaster = false;
    [SerializeField] private int masterGloopChildrenCount = 2;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private float knockbackPauseDuration = 1f;

    [SerializeField] private AudioClip gloopHitSfx;
    [SerializeField] private float gloopHitSfxVolume = 1f;

    [SerializeField] private GameObject gloop;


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

        float x = _isStopped ? Math.Sign(_rb.linearVelocity.x) *2 : moveSpeed;
        _rb.linearVelocity = new Vector2(x, _rb.linearVelocity.y);
        FlipFacing();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Gloop - Enter Trigger");
    }

    private void OnTriggerExit2D(Collider2D other)
    {

        if (_isStopped) return;
        
        
        moveSpeed = -moveSpeed;
        
    }


    private void FlipFacing()
    {
        var direction = Mathf.Sign(_rb.linearVelocity.x);
        transform.localScale = new Vector3(Math.Abs(transform.localScale.x) * direction, transform.localScale.y, transform.localScale.z);
        Debug.Log(direction);
    }   

    public void Hit()
    {
        _stopTimer = knockbackPauseDuration ;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x  , jumpForce);

        Vector3 playPos = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -10);
        AudioSource.PlayClipAtPoint(gloopHitSfx, playPos, gloopHitSfxVolume);

    }

    public void Die()
    {

        if (isMaster)
        {
            for(int i = 0; i < masterGloopChildrenCount;  i++)
                Instantiate(gloop, transform.position , transform.rotation);
        }
        Destroy(gameObject, 2f);
        _boxColliders[0].enabled = false;
    }
}