using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int HealthPoints = 2;

    public void TakeDamage()
    {
        if (--HealthPoints == 0)
        {
            Destroy(gameObject);
        }
        else
        {
            GetComponent<GloopMovement>().TakeDamage();
        }
    }
}