using UnityEngine;
// CoinPickup: a coin that Evren collects by touching it.
// Needs a Collider 2D with Is Trigger on the same GameObject.
public class CoinPickup : MonoBehaviour
{

    private Animator _anim;
    private static readonly int PickupHash = Animator.StringToHash("Pickup");

    [SerializeField] AudioClip coinPickupSFX; // SFX: sound effect
    [SerializeField] float sfxVolume = 0.5f; // 0 is silent, 1 is full volume

    bool wasCollected;


    public void Awake()
    {
        _anim = GetComponent<Animator>();
    }
    // Unity sends this message when another collider enters this trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // was it Evren who touched the coin?
        {

            if (!other.CompareTag("Player")) return; // only Evren collects coins
            if (wasCollected) return; // his second collider: the coin is taken already
            wasCollected = true;
            FindAnyObjectByType<GameSession>().AddCoin();

            _anim.SetTrigger(PickupHash);
            // A sound that outlives the coin. It is played where the camera is,
            // so that it is equally loud wherever the coin was.
            Vector3 playPos = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -10);

            AudioSource.PlayClipAtPoint(coinPickupSFX, playPos, sfxVolume);

            Destroy(gameObject , 1f ); // the coin goes, not Evren
        }
    }
}