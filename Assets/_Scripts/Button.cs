using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TrapButton : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private GameObject traps;

    [Header("Timing")]
    [SerializeField] private float disableDuration = 5f;
    [SerializeField] private float flickerTime = 1.5f;  
    [SerializeField] private bool restartTimerOnRepress = true;

    [Header("Who can press it")]
    [SerializeField] private string playerTag = "Player";

    [Header("Animator")]
    private static readonly int IsOnHash = Animator.StringToHash("IsON");
    private static readonly int FlickerHash = Animator.StringToHash("Flicker");

    private Animator _anim; 
    private Coroutine _routine;
    private bool _isFlickering;

    private TilemapRenderer _trapRenderer;
    private Collider2D[] _trapColliders;

    private void Awake()
    {
        _anim = GetComponent<Animator>();

        _trapRenderer = traps.GetComponent<TilemapRenderer>();
        _trapColliders = traps.GetComponents<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (!other.CompareTag(playerTag)) return;

        if (_routine != null)
        { 
            if (!restartTimerOnRepress) return;
            StopCoroutine(_routine);
            _routine = null;
        }

        _routine = StartCoroutine(DisableTrapsRoutine());
    }

    private IEnumerator DisableTrapsRoutine()
    { 
        if (_isFlickering)
        {
            _anim.ResetTrigger(FlickerHash);
            _isFlickering = false;
        }

        SetTraps(false);

        yield return new WaitForSeconds(Mathf.Max(0f, disableDuration - flickerTime));

        _isFlickering = true;
        _anim.SetTrigger(FlickerHash);
        yield return new WaitForSeconds(flickerTime);

        _isFlickering = false;
        SetTraps(true);
        _routine = null;
    }

    private void SetTraps(bool on)
    {
        _trapRenderer.enabled = on;
        foreach (var c in _trapColliders) c.enabled = on;

        _anim.SetBool(IsOnHash, !on);
    }
}