using System.Collections;
using TMPro;
using UnityEngine;

public class enemySpawnerManager : MonoBehaviour
{
    public int stage = 1;

    public TMP_Text levelClearedLabel;
    public audioManager audioManager;

    [Header("Spawner Transform")]
    public Transform topSpawner;
    public Transform topLeftSpawner;
    public Transform topRightSpawner;
    public Transform LeftSpawner;
    public Transform RightSpawner;

    [Header("Enemy Prefab")]
    public GameObject enemyDownAndStay;
    public GameObject enemyRotating;
    public GameObject enemyRotatingLeft;
    public GameObject enemyBasicLeft;
    public GameObject enemyBasicRight;
    public GameObject bossEnemy;


    public GameObject winMenu;
    public pointsManager pointsManager;


    private void Start()
    {
        StartCoroutine("stage" + stage.ToString());
       
    }

    private void checkEmpty()
    {
        if(topLeftSpawner.childCount+ topRightSpawner.childCount + LeftSpawner.childCount+ RightSpawner.childCount==0)
        {
            levelClearedLabel.text = "Stage "+ stage.ToString() + " Cleared";
            levelClearedLabel.enabled=true;
            stage++;
            if (stage < 4)
                StartCoroutine("stage" + stage.ToString(), 1f);
            else if (stage == 4)
                StartCoroutine("Boss", 1f);
            else
                WinScreen();


        }
        else
        {
            Invoke("checkEmpty", 2f);
        }

    }

    IEnumerator stage1()
    {
        levelClearedLabel.enabled = false;
        Instantiate(enemyDownAndStay, topSpawner.position, transform.rotation, topSpawner);
        for (int i = 0; i < 3; i++)
        {
            Instantiate(enemyBasicLeft, topLeftSpawner.position, transform.rotation, topLeftSpawner);
            Instantiate(enemyBasicRight, topRightSpawner.position, transform.rotation, topRightSpawner);
            yield return new WaitForSeconds(1f);
        }


        yield return new WaitForSeconds(2f);
        for (int i = 0; i < 5; i++)
        {
            Instantiate(enemyRotatingLeft, RightSpawner.position, transform.rotation, RightSpawner);
            Instantiate(enemyRotating, LeftSpawner.position, transform.rotation, LeftSpawner);
            yield return new WaitForSeconds(0.7f);
        }

        yield return new WaitForSeconds(3f);

        Instantiate(enemyDownAndStay, topLeftSpawner.position, transform.rotation, topLeftSpawner);
        Instantiate(enemyDownAndStay, topRightSpawner.position, transform.rotation, topRightSpawner);

        GameObject basic= Instantiate(enemyBasicLeft, LeftSpawner.position, transform.rotation, LeftSpawner);
        basic.GetComponent<basicEnemyMovement>().path = "LeftToTopPath";
        //RightToTopPath
        basic = Instantiate(enemyBasicRight, RightSpawner.position, transform.rotation, RightSpawner);
        basic.GetComponent<basicEnemyMovement>().path = "RightToTopPath";






        Invoke("checkEmpty", 2f);
    }

    IEnumerator stage2()
    {
        yield return new WaitForSeconds(1.5f);
        levelClearedLabel.enabled = false;

        for(int i=0; i < 10; i++)
        {
            Instantiate(enemyBasicLeft, topLeftSpawner.position, transform.rotation, topLeftSpawner);
            Instantiate(enemyBasicRight, topRightSpawner.position, transform.rotation, topRightSpawner);
            yield return new WaitForSeconds(1.2f);
        }

        yield return new WaitForSeconds(2.5f);

        Instantiate(enemyDownAndStay, topSpawner.position, transform.rotation, topSpawner);
        Instantiate(enemyDownAndStay, topLeftSpawner.position, transform.rotation, topLeftSpawner);
        Instantiate(enemyDownAndStay, topRightSpawner.position, transform.rotation, topRightSpawner);

        for (int i = 0; i < 2; i++)
        {
            Instantiate(enemyRotatingLeft, RightSpawner.position, transform.rotation, RightSpawner);
            Instantiate(enemyRotating, LeftSpawner.position, transform.rotation, LeftSpawner);
            yield return new WaitForSeconds(0.7f);
        }

        yield return new WaitForSeconds(2.5f);

        Instantiate(enemyDownAndStay, topSpawner.position, transform.rotation, topSpawner);

        for (int i = 0; i < 6; i++)
        {
            GameObject basic = Instantiate(enemyBasicLeft, LeftSpawner.position, transform.rotation, LeftSpawner);
            basic.GetComponent<basicEnemyMovement>().path = "LeftToTopPath";
            basic = Instantiate(enemyBasicRight, RightSpawner.position, transform.rotation, RightSpawner);
            basic.GetComponent<basicEnemyMovement>().path = "RightToTopPath";
            yield return new WaitForSeconds(1.2f);
        }

        Instantiate(enemyDownAndStay, topSpawner.position, transform.rotation, topSpawner);


        Invoke("checkEmpty", 2f);
    }

    IEnumerator stage3()
    {
        yield return new WaitForSeconds(1.5f);
        levelClearedLabel.enabled = false;

        for (int i = 0; i < 8; i++)
        {
            Instantiate(enemyRotatingLeft, RightSpawner.position, transform.rotation, RightSpawner);
            Instantiate(enemyRotating, LeftSpawner.position, transform.rotation, LeftSpawner);
            yield return new WaitForSeconds(0.7f);
        }

        for (int i = 0; i < 2; i++)
        {
            GameObject basic = Instantiate(enemyBasicLeft, LeftSpawner.position, transform.rotation, LeftSpawner);
            basic.GetComponent<basicEnemyMovement>().path = "LeftToTopPath";
            basic = Instantiate(enemyBasicRight, RightSpawner.position, transform.rotation, RightSpawner);
            basic.GetComponent<basicEnemyMovement>().path = "RightToTopPath";
            yield return new WaitForSeconds(1f);
        }

        yield return new WaitForSeconds(2.5f);

        Instantiate(enemyDownAndStay, topSpawner.position, transform.rotation, topSpawner);
        Instantiate(enemyBasicLeft, topLeftSpawner.position, transform.rotation, topLeftSpawner);
        Instantiate(enemyBasicRight, topRightSpawner.position, transform.rotation, topRightSpawner);

        for (int i = 0; i < 4; i++)
        {
            GameObject basic=Instantiate(enemyRotatingLeft, RightSpawner.position, transform.rotation, RightSpawner);
            basic.GetComponent<enemyRotatingintoBattle>().rotateAround.transform.Translate(Vector2.down*2);
            basic=Instantiate(enemyRotating, LeftSpawner.position, transform.rotation, LeftSpawner);
            basic.GetComponent<enemyRotatingintoBattle>().rotateAround.transform.Translate(Vector2.down * 3);
            yield return new WaitForSeconds(0.7f);
        }

        yield return new WaitForSeconds(1.5f);

        Instantiate(enemyDownAndStay, topSpawner.position, transform.rotation, topSpawner);
        Instantiate(enemyDownAndStay, topLeftSpawner.position, transform.rotation, topLeftSpawner);
        Instantiate(enemyDownAndStay, topRightSpawner.position, transform.rotation, topRightSpawner);


        Invoke("checkEmpty", 2f);
    }

    IEnumerator Boss()
    {
        yield return new WaitForSeconds(1.5f);
        audioManager.PlayBossMusic();
        levelClearedLabel.enabled = false;

        Instantiate(bossEnemy, topSpawner.position, transform.rotation, topSpawner);

        Invoke("checkEmpty", 2f);
    }

    private void WinScreen()
    {

        Time.timeScale = 0;
        AudioListener.pause = true;
        winMenu.GetComponentInChildren<TMP_Text>().text += pointsManager.points;
        winMenu.SetActive(true);

    }

}
