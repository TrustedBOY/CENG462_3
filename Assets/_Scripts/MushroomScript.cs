using System;
using UnityEngine;

public class MushroomScript : MonoBehaviour
{
    private static readonly int Trigger = Animator.StringToHash("Trigger");
    private Animator _anim;

    [SerializeField] AudioClip bounceSFX; // SFX: sound effect
    [SerializeField] float sfxVolume = 0.5f; // 0 is silent, 1 is full volume

    public void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        Vector3 playPos = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -10);
        AudioSource.PlayClipAtPoint(bounceSFX, playPos, sfxVolume);
        _anim.SetTrigger(Trigger);
    }
}
