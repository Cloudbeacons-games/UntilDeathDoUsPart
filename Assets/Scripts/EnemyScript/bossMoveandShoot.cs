using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class bossMoveandShoot : MonoBehaviour
{
    [SerializeField]
    private float speed = 2f;

    private Rigidbody2D rb;


    public GameObject bulletPrefab;
    public float fireForce = 20f;

    float anglepatterns = 0;
    [SerializeField]
    private float fireRate = 0.15f, cricleShootRate = 3f ,patternsRate =0.4f;


    [SerializeField]
    private int circleBulletsAmount = 10, fireBulletAmount = 3;


    private int spraycount;

    [SerializeField]
    private float startAngle = 90f, endAngle = 270f;

    [SerializeField]
    private bool fireBool = true, circleShootBool = true;

    public bool follow = false;

    private bool secondPhase = false, thirdPhase=false;


    public GameObject player;
    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody2D>();
        spraycount = circleBulletsAmount;


    }
    private void Start()
    {
        if (fireBool)
            StartCoroutine("Fire");
        if (circleShootBool)
            StartCoroutine("CircleShoot",5f);
    }

    private void Update()
    {
        if (transform.position.y > 1f)
            rb.linearVelocity = Vector2.down * speed;
        else
        {
            rb.linearVelocity = Vector2.right * speed;
        }

        if(GetComponent<LifeManager>().life<=90 && !secondPhase)
        {
            secondPhase = true;
            fireRate = 0.25f;
            fireForce *= 1.5f;
            fireBulletAmount = 5;
            circleShootBool = false;
            InvokeRepeating("patterns",0f,patternsRate);
        }

        if(GetComponent<LifeManager>().life <= 45 && !thirdPhase)
        {
            thirdPhase = true;
            circleShootBool = true;
            StartCoroutine("CircleShoot", 3f);
        }

    }

    private void patterns()
    {
        

        for (int i = 0;i<=1;i++)
        {
            float bulDirX = transform.position.x + Mathf.Sin(((anglepatterns + 180f * i) * Mathf.PI) / 180f);
            float bulDirY = transform.position.y + Mathf.Cos(((anglepatterns + 180f*i) * Mathf.PI) / 180f);
            Vector3 bulMoveVector = new Vector3(bulDirX, bulDirY, 0f);
            Vector2 bulDir = (bulMoveVector - transform.position).normalized;

            GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
            bullet.GetComponent<Rigidbody2D>().AddForce(bulDir * fireForce, ForceMode2D.Impulse);
        }

        anglepatterns += 10f;

        if(anglepatterns >=360f)
            anglepatterns = 0;

    }
    

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("leftBound") || collision.gameObject.name.Contains("rightBound"))
            speed *= -1;

    }


    IEnumerator Fire()
    {
        if (fireBool)
        {
            for (int i = 0; i < fireBulletAmount; i++)
            {
                GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
                if (follow)
                {
                    Vector2 aimDirection = player.transform.position - transform.position - new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f));
                    bullet.GetComponent<Rigidbody2D>().AddForce(aimDirection.normalized * fireForce, ForceMode2D.Impulse);
                }
                else
                    bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.down * fireForce, ForceMode2D.Impulse);
            }
            yield return new WaitForSeconds(fireRate);

            StartCoroutine(Fire());
        }    
        
    }

    IEnumerator CircleShoot(float wait)
    {
        if (circleShootBool)
        {
            
            float angleStep = (endAngle - startAngle) / circleBulletsAmount;
            float angle = startAngle;

            for (int i = 0; i < circleBulletsAmount; i++)
            {

                for (int j = 0; j < fireBulletAmount; j++)
                {
                    float bulDirX = transform.position.x + Mathf.Sin(((angle + j * 2) * Mathf.PI) / 180f);
                    float bulDirY = transform.position.y + Mathf.Cos(((angle + j * 2) * Mathf.PI) / 180f);


                    Vector3 bulMoveVector = new Vector3(bulDirX, bulDirY, 0f);
                    Vector2 bulDir = (bulMoveVector - transform.position).normalized;

                    GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
                    bullet.GetComponent<Rigidbody2D>().AddForce(bulDir * fireForce, ForceMode2D.Impulse);
                }

                angle += angleStep;
            }

            if (spraycount > 0)
            {
                spraycount--;
                yield return new WaitForSeconds(cricleShootRate);
            }
            else
            {
                yield return new WaitForSeconds(wait);
                spraycount = circleBulletsAmount;
            }

            StartCoroutine(CircleShoot(wait));
            
        }
            

    }
}
