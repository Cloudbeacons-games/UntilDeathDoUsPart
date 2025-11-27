using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playerLifeManager : MonoBehaviour
{
    public float life = 3f;
    public bool invulnerable = false;

    public GameObject playerSprite;

    public GameObject[] hearts;

    public GameObject deathMenu;

    public pointsManager pManager;

    public void decreaseLife(float dmg)
    {
        if (!invulnerable)
        {
            if (pManager.multiplier >= 2.0f)
                pManager.multiplier -= 1f;
            else
                pManager.multiplier = 1.0f;
            life -= dmg;
            Destroy(hearts[Convert.ToInt32(life)]);
            if (life <= 0)
            {
                Destroy(gameObject);
                DeathScreen();
            }
            StartCoroutine(invulnerability());
        }
        

    }
    IEnumerator invulnerability()
    {
        invulnerable = true;
        playerSprite.GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(0.4f);
        playerSprite.GetComponent<SpriteRenderer>().enabled = true;
        yield return new WaitForSeconds(0.4f);
        playerSprite.GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(0.4f);
        playerSprite.GetComponent<SpriteRenderer>().enabled = true;
        yield return new WaitForSeconds(0.4f);
        playerSprite.GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(0.4f);
        playerSprite.GetComponent<SpriteRenderer>().enabled = true;
        invulnerable = false;
    }

    private void DeathScreen()
    {   
        
        Time.timeScale = 0;
        AudioListener.pause = true;
        deathMenu.SetActive(true);
        
    }
}
