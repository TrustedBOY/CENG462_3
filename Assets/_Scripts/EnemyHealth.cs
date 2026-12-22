using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int healthPoints = 2;

    private BoxCollider2D[] _colliders;
    public void Awake()
    {
        _colliders = GetComponents<BoxCollider2D>();
    }

    public void Hit()
    {
        GetComponent<GloopMovement>().Hit();
        
        if (--healthPoints == 0)
        {
            Destroy(gameObject , 2f);
            _colliders[0].enabled = false;
        }
        // else
        // {
        //     
        // }
    }
}