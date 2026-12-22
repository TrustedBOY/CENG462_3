using UnityEngine;
// Bullet: a star that Evren fires. It flies straight ahead, the way Evren faced
// when he fired, at a steady speed.
public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f; // units per second
    [SerializeField] float lifeTime = 2f;
    [SerializeField] GameObject startPrefab;
    [SerializeField] Transform hitPoint;
    Rigidbody2D body; // moves the star; no gravity acts on it
    float xSpeed; // the star's velocity along x: + right, - left


    void Start()
    {
        Destroy(gameObject, lifeTime);
        
        body = GetComponent<Rigidbody2D>(); // look it up once and keep it
                                            // The scene holds one PlayerMovement, Evren's. Searching the scene is
                                            // slow, so the star does it once, as it appears, and never in Update.
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        // Evren's scale x is 1 while he faces right and -1 while he faces left.
        xSpeed = player.transform.localScale.x * bulletSpeed;

        if (xSpeed < 0)
        {
            FlipFace();
        }



        body.linearVelocity = new Vector2(xSpeed, 3f);
    }
    void Update()
    {
        // Straight ahead at a steady speed, never up or down.
        
    }

    private void FlipFace()
    {
        transform.localScale = new Vector2(transform.localScale.x * -1 ,transform.localScale.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        body.linearVelocity = Vector2.zero;
        body.gravityScale = 0;

        

        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (collision.gameObject.TryGetComponent<EnemyHealth>(out var enemy))
            {
                enemy.Hit();
            }
            else 
            {
                Destroy(collision.gameObject);
            }
            
            Destroy(gameObject);
            return;

        }

        Instantiate(startPrefab, hitPoint.position, hitPoint.rotation);

        Destroy(gameObject , 0.5f) ;



    }
}