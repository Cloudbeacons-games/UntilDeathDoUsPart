using System.IO;
using UnityEngine;

public class LifeManager : MonoBehaviour
{
    public float life = 5f;
    private GameObject deathExplosion;
    public pointsManager pManager;
    public enemySpawnerManager esManager;

    private void Start()
    {

        esManager=GameObject.Find("EnemySpawner").GetComponent<enemySpawnerManager>();
        pManager = GameObject.Find("GameManager").GetComponent<pointsManager>();
        deathExplosion = GameObject.Find("enemyExplosionParticle");

        life *= esManager.stage;
    }
    public void decreaseLife(float dmg)
    {
        life-=dmg;
        if (life <= 0)
        {
            pManager.addPoints();
            GameObject explosion=Instantiate(deathExplosion,transform.position,Quaternion.identity);
            explosion.GetComponent<ParticleSystem>().Play();
            Destroy(gameObject);

        }
    }
}
