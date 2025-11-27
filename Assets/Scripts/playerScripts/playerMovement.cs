using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Vector2 movement;
    private playerShooting playerShooting;

    private Rigidbody2D rb;
    private bool canAttack = true;
    private bool canPerformAction = true;
    private int specialCharge = 3;


    
    private playerLifeManager pLifeManager;
    private void Awake()
    {
        
        rb=GetComponent<Rigidbody2D>();
        playerShooting=GetComponentInChildren<playerShooting>();
        pLifeManager = GetComponent<playerLifeManager>();

    }

    private void Update()
    {
        
        movement.Set(inputManager.movement.x, inputManager.movement.y);



        if (!inputManager.slowing)
        {
            rb.linearVelocity = movement * moveSpeed;
            GetComponent<SpriteRenderer>().enabled = false;
        }
        else
        {
            rb.linearVelocity = movement * (moveSpeed / 2f);
            GetComponent<SpriteRenderer>().enabled = true;
        }

        if (canPerformAction)
        {
            if (inputManager.attacking && canAttack)
            {
                StartCoroutine(attack());
            }

            if (inputManager.specialAttack && specialCharge != 0)
            {
                //StartCoroutine(specialAttack());
            }
        }
        

    }

    private IEnumerator attack()
    {
        canAttack = false;
        playerShooting.Fire();
        yield return new WaitForSeconds(0.12f);
        canAttack = true;
    }

    IEnumerator specialAttack()
    {
        canPerformAction = false;
        canAttack = false;
        Debug.Log("Boom");
        yield return new WaitForSeconds(1.5f);
        specialCharge--;
        canAttack = true;
        canPerformAction = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name.Contains("Enemy"))
            pLifeManager.decreaseLife(1f);

    }
}
