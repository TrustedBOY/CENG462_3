using System;
using UnityEngine;

public class MushroomScript : MonoBehaviour
{
    private static readonly int Trigger = Animator.StringToHash("Trigger");
    private Animator _anim;

    public void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        _anim.SetTrigger(Trigger);
    }
}
