using UnityEngine;
using UnityEngine.UIElements;

public class enemyShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireForce = 20f;
    

    [SerializeField]
    private float fireRate = 0.15f, cricleShootRate = 3f;
    

    [SerializeField]
    private int circleBulletsAmount = 10,fireBulletAmount=3;


    [SerializeField]
    private float startAngle = 90f, endAngle = 270f;

    [SerializeField]
    private bool fireBool = true, circleShootBool = true;

    public bool follow = false;


    public GameObject player;
    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void Start()
    {
        if(fireBool)
            InvokeRepeating("Fire", 0.5f, fireRate);
        if(circleShootBool)
            InvokeRepeating("CircleShoot", 2f, cricleShootRate);
    }
    public void Fire()
    {
        for(int i = 0;i<fireBulletAmount;i++)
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
    }

    public void CircleShoot()
    {
        float angleStep = (endAngle - startAngle) / circleBulletsAmount;
        float angle = startAngle;

        for (int i = 0; i < circleBulletsAmount; i++)
        {
            for (int j = 0; j < fireBulletAmount; j++)
            {
                float bulDirX = transform.position.x + Mathf.Sin(((angle+j*2) * Mathf.PI) / 180f);
                float bulDirY = transform.position.y + Mathf.Cos(((angle + j * 2) * Mathf.PI) / 180f);


                Vector3 bulMoveVector = new Vector3(bulDirX, bulDirY, 0f);
                Vector2 bulDir = (bulMoveVector - transform.position).normalized;

                GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
                bullet.GetComponent<Rigidbody2D>().AddForce(bulDir * fireForce, ForceMode2D.Impulse);
            }
            
            angle += angleStep;
        }
    }
}
