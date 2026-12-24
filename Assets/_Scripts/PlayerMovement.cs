using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{

    private Coroutine deathCoroutine;


    private static readonly int IsRunningHash = Animator.StringToHash("isRunning");
    private static readonly int IsJumpingHash = Animator.StringToHash("isJumping");
    private static readonly int IsClimbingHash = Animator.StringToHash("isClimbing");
    private static readonly int DyingHash = Animator.StringToHash("Dying");
    private static readonly int ReviveHash = Animator.StringToHash("Revive");
    private static readonly int ShootHash = Animator.StringToHash("Shoot");

    [Header("Speed Settings")] 
    [SerializeField] [Range(0f, 20f)] private float runSpeed = 10f;

    [SerializeField] [Range(0, 30f)] private float jumpSpeed = 15f;
    [SerializeField] [Range(0f, 20f)] private float climbSpeed = 10f;
    [SerializeField] [Range(0f, 30f)] private float maxFallSpeed = 22f;

    [Header("ETC Settings")] 
    [SerializeField] [Range(0f, 1f)] private float coyoteThreshold = 0.5f;

    [SerializeField] [Range(0f, 1f)] private float ladderJumpCooldown = 0.2f;
    
    [Header("Death")]
    [SerializeField] Vector2 deathKick = new Vector2(10f, 20f);
    private Animator _anim;

    [Header("Bullet")]
    [SerializeField] private Transform gun;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float reloadTime = 0.5f;
    private float _lastShotTime = -10f;

    [Header("Audio")]
    [SerializeField] AudioClip shootSfx;
    [SerializeField] float shootSfxVolume = 1f; 
    [SerializeField] AudioClip deathSfx;
    [SerializeField] float deathSfxVolume = 1f;
    [SerializeField] AudioClip healSfx;
    [SerializeField] float healSfxVolume = 1f;



    private Vector2 _moveInput;

    private Rigidbody2D _rb;

    // Colliders
    // private CapsuleCollider2D _bodyCollider;
    private BoxCollider2D _bodyCollider;
    private BoxCollider2D _feetCollider;

    // Masks
    private int _climbingMask;
    private int _groundMask;
    private int _jumpableMask;
    private int _enemyMask;
    private LayerMask _dangerMask;
    private LayerMask _bouncingMask;

    // Default values
    private float _gravityScaleDefault;
    private Vector2 _spawnPointDefault;

    // Gravity
    private float _lastGroundTouchTime = -10f;
    private float _lastJumpTime = -10f;


    [SerializeField] private bool isAlive = true;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();

        BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();

        // _bodyCollider = GetComponent<CapsuleCollider2D>();
        _bodyCollider = colliders[0];
        _feetCollider = colliders[1];

        _groundMask = LayerMask.GetMask("Ground");
        _climbingMask = LayerMask.GetMask("Climbing");
        _jumpableMask = LayerMask.GetMask("Ground", "Climbing");
        _enemyMask = LayerMask.GetMask("Enemy");
        _dangerMask = LayerMask.GetMask("Enemy" , "Hazards");
        _bouncingMask = LayerMask.GetMask("Bouncing");

        _gravityScaleDefault = _rb.gravityScale;
        _spawnPointDefault = transform.position;
    }

    private void Update()
    {
        if (IsOnGround())
        {
            _anim.SetBool(IsJumpingHash, false);
            _lastGroundTouchTime = Time.time;
        }
    }

    private void FixedUpdate()
    {
        // Debug.Log(_rb.linearVelocityY);
        // if (_rb.linearVelocityY < -maxFallSpeed)
        // {
        //     _rb.linearVelocity = new Vector2(_rb.linearVelocityX, -maxFallSpeed);
        // }

        if (!isAlive)
        {
            //Revive(_spawnPointDefault);
        }
        Run();
        ClimbLadder();
        FlipSprite();
        // Die();
    }

    private void OnMove(InputValue value)
    {

        _moveInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (!isAlive)
        {
            // Revive();
            return;
        }

        // Variable jump height: cut upward velocity when the jump button is released
        if (!value.isPressed)
        {
            if (_rb.linearVelocity.y > 0f)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y / 2f);
            return;
        }

        var canCoyoteJump = Time.time - _lastGroundTouchTime <= coyoteThreshold;
        if (!IsOnGround() && !canCoyoteJump) return;

        // Record jump time so ClimbLadder() ignores the ladder for 0.2s
        _lastJumpTime = Time.time;
        _lastGroundTouchTime = -10f;

        // Restore normal gravity before applying upward jump velocity
        _rb.gravityScale = _gravityScaleDefault;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpSpeed);

        _anim.SetBool(IsClimbingHash, false);
        _anim.SetBool(IsJumpingHash, true);
    }

    private void OnAttack(InputValue value)
    {
        if (!isAlive) return;

        if (Time.time - _lastShotTime < reloadTime) return;

        _lastShotTime = Time.time;

        _anim.SetTrigger(ShootHash);
        Instantiate(bullet, gun.position, transform.rotation);
        Vector3 playPos = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -10);
        AudioSource.PlayClipAtPoint(shootSfx, playPos, shootSfxVolume);
    }

    private void OnHeal(InputValue value)
    {
        if (FindAnyObjectByType<GameSession>().CoinsToLive())
        {
            Vector3 playPos = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -10);
            AudioSource.PlayClipAtPoint(healSfx, playPos, healSfxVolume);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        // Debug.Log("Triggered");
        
        var kickDirection = other.transform.position.x < transform.position.x
            ? 1
            : -1;
        
        Die(kickDirection);
        
        if (!isAlive) return;

        if (!_feetCollider.IsTouchingLayers(_bouncingMask)) return;

        _rb.linearVelocity = new Vector2(_rb.linearVelocityX, 30);
    }

    private void Run()
    {
        if (!isAlive) return;

        var playerVelocity = new Vector2(_moveInput.x * runSpeed, _rb.linearVelocity.y);
        _rb.linearVelocity = playerVelocity;

        _anim.SetBool(IsRunningHash, IsMovingHorizontally());
    }

    private void ClimbLadder()
    {
        if (!isAlive) return;

        // Skip ladder physics briefly after jumping so we don't cancel jump velocity or zero out gravity
        if (Time.time - _lastJumpTime < ladderJumpCooldown) return;

        if (!_bodyCollider.IsTouchingLayers(_climbingMask))
        {
            _rb.gravityScale = _gravityScaleDefault;
            _anim.SetBool(IsClimbingHash, false);
            return;
        }

        var climbVelocity = new Vector2(_rb.linearVelocity.x, _moveInput.y * climbSpeed);
        _rb.linearVelocity = climbVelocity;
        _rb.gravityScale = 0f;

        _anim.SetBool(IsClimbingHash, IsMovingVertically());
    }

    private void FlipSprite()
    {
        if (!isAlive) return;

        if (IsMovingHorizontally())
        {
            var direction = Mathf.Sign(_rb.linearVelocity.x);
            transform.localScale = new Vector3(Math.Abs(transform.localScale.x) * direction, transform.localScale.y,
                transform.localScale.z);
        }
    }

    private bool IsMovingHorizontally()
    {
        return Mathf.Abs(_rb.linearVelocity.x) > Mathf.Epsilon;
    }

    private bool IsFallingVertically()
    {
        return _rb.linearVelocity.y < -Mathf.Epsilon;
    }

    private bool IsMovingVertically()
    {
        return Mathf.Abs(_rb.linearVelocity.y) > Mathf.Epsilon;
    }

    private bool IsOnGround()
    {
        // return _feetCollider.IsTouchingLayers(_groundMask) || _feetCollider.IsTouchingLayers(_climbingMask);

        // During the 0.2s post-jump window, only count actual Ground (not the ladder we just jumped off)
        if (Time.time - _lastJumpTime < ladderJumpCooldown) return _feetCollider.IsTouchingLayers(_groundMask);

        return _feetCollider.IsTouchingLayers(_jumpableMask) || _bodyCollider.IsTouchingLayers(_climbingMask);
    }

    public void Revive()
    {
        Revive(_spawnPointDefault);
    }

    private bool Revive(Vector2 spawnPoint)
    {
        if (isAlive) return false;

        if (deathCoroutine != null)
        {
            StopCoroutine(deathCoroutine);
            deathCoroutine = null;
        }

        isAlive = true;
        _rb.gravityScale = _gravityScaleDefault;

        _rb.linearVelocity = Vector2.zero;

        transform.position = spawnPoint;
        _anim.SetTrigger(ReviveHash);
        _feetCollider.enabled = true;
        _bodyCollider.enabled = true;

        return true;
    }
    private bool Die(int kickDirection)
    {
        if (!isAlive) return false;                          // ← the real fix
        if (!_rb.IsTouchingLayers(_dangerMask)) return false;

        isAlive = false;
        _anim.SetTrigger(DyingHash);
        _rb.gravityScale = _gravityScaleDefault;
        _rb.linearVelocity = new Vector2(deathKick.x * kickDirection, deathKick.y);
        _feetCollider.enabled = false;
        _bodyCollider.enabled = false;

        Vector3 playPos = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -10);

        AudioSource.PlayClipAtPoint(deathSfx, playPos, deathSfxVolume);


        // Safety net: never leave an old coroutine running
        if (deathCoroutine != null) StopCoroutine(deathCoroutine);
        deathCoroutine = StartCoroutine(StopMovement());

        // Lives and reloads are the GameSession's job. Find it, and tell it.
        FindAnyObjectByType<GameSession>().ProcessPlayerDeath();

        return true;
    }



    private IEnumerator StopMovement()
    {
        yield return new WaitForSeconds(3f);

        if (isAlive) yield break;   // belt + suspenders: never freeze a living player

        _rb.gravityScale = 0;
        _rb.linearVelocity = Vector2.zero;
        deathCoroutine = null;
    }
}