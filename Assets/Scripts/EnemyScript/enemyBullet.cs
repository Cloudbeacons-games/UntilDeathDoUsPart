using UnityEngine;

public class enemyBullet : MonoBehaviour
{
    float dmg = 1f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
        if (collision.gameObject.layer == 3)
            collision.gameObject.GetComponent<playerLifeManager>().decreaseLife(dmg);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
