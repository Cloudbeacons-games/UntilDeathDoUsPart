using UnityEngine;

public class basicEnemyMovement : MonoBehaviour
{
    private Transform transformPoint;
    [SerializeField] private float speed;

    public string path;


    private int pointsIndex=0;

    
    void Start()
    {
        transformPoint = GameObject.Find(path).GetComponentInChildren<Transform>();
        transform.position = transformPoint.GetChild(pointsIndex).transform.position;
    }

    
    void Update()
    {
        if(pointsIndex<= transformPoint.childCount-1)
        {
            transform.position = Vector2.MoveTowards(transform.position, transformPoint.GetChild(pointsIndex).transform.position,speed*Time.deltaTime);

            if(transform.position == transformPoint.GetChild(pointsIndex).transform.position )
            {
                pointsIndex++;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("Visual"))
            GetComponent<SpriteRenderer>().enabled = !GetComponent<SpriteRenderer>().enabled;
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

}
