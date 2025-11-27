using UnityEngine;

public class downAndFollowMovementScript : MonoBehaviour
{
    [SerializeField]
    private float speed = 2f;

    private float height;

    private Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        height = Random.Range(1f, 3f);
    }
    private void Update()
    {
        if(transform.position.y>height)
            rb.linearVelocity = Vector2.down * speed;
        else
            rb.linearVelocity = Vector2.zero;
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
