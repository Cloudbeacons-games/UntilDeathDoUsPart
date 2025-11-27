using UnityEngine;

public class enemyRotatingintoBattle : MonoBehaviour
{
    public float rotationSpeed = 10f;
    public float speed = 3f;
    public Transform rotateAround;

    private Rigidbody2D rb;
    private string spawnWall="";

    private void Awake()
    {
        int ran = Random.Range(0, 2);
        
        if (ran == 0)
            rotationSpeed *= 1;
        else
            rotationSpeed *= -1;

        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        transform.RotateAround(rotateAround.position,Vector3.forward,rotationSpeed*Time.deltaTime);
        
        rb.linearVelocity = Vector2.right*speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("Visual")&& collision.gameObject.name!=spawnWall)
        {
            if(spawnWall!="")
                Destroy(gameObject);
            else
            {
                spawnWall = collision.gameObject.name;
                GetComponent<SpriteRenderer>().enabled = !GetComponent<SpriteRenderer>().enabled;
            }
            
        }
    }

    


}
