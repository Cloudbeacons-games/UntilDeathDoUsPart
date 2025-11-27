using System;
using UnityEngine;

public class playerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireForce = 20f;
    public pointsManager pManager;

    private float startAngle = 30f, endAngle = 210f;

    public void Fire()
    {
        float angleStep = (endAngle - startAngle) / Mathf.FloorToInt(pManager.multiplier);
        float angle = 0;


        for (int i=0;i<= Mathf.FloorToInt(pManager.multiplier/2);i++)
        {
            float bulDirX = transform.position.x + Mathf.Sin(((angle + i * 3) * Mathf.PI) / 180f);
            float bulDirY = transform.position.y + Mathf.Cos(((angle + i * 3) * Mathf.PI) / 180f);


            Vector3 bulMoveVector = new Vector3(bulDirX, bulDirY, 0f);
            Vector2 bulDir = (bulMoveVector - transform.position).normalized;

            
            GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
            bullet.GetComponent<Rigidbody2D>().AddForce(bulDir * fireForce, ForceMode2D.Impulse);
        }
        
    }
}
