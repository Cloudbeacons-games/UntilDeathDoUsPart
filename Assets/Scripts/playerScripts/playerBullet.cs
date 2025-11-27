using UnityEngine;

public class playerBullet : MonoBehaviour
{
    
    float dmg = 1f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
        if (collision.gameObject.layer == 6)
            collision.gameObject.GetComponent<LifeManager>().decreaseLife(dmg);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.name.Contains("Visual")|| collision.gameObject.name.Contains("top"))
            Destroy(gameObject);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
