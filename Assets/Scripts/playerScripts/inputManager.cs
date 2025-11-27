using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class inputManager : MonoBehaviour
{
    public static Vector2 movement;
    public GameObject pauseMenu;

    private PlayerInput playerInput;
    private InputAction moveAction;

    public static bool attacking;
    public static bool specialAttack;
    public static bool slowing;

    public bool pause = false;
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];

        playerInput.actions["Attack"].performed += attackPerformed;
        playerInput.actions["Special"].performed += specialPerformed;
        playerInput.actions["Slow"].performed += slowPerformed;
        playerInput.actions["Attack"].canceled += attackCanceled;
        playerInput.actions["Special"].canceled += specialCanceled;
        playerInput.actions["Slow"].canceled += slowCanceled;
    }

    private void specialPerformed(InputAction.CallbackContext context)
    {
        specialAttack=true;
    }

    private void specialCanceled(InputAction.CallbackContext context)
    {
        specialAttack = false;
    }

    private void slowCanceled(InputAction.CallbackContext context)
    {
        slowing = false;
    }

    private void attackCanceled(InputAction.CallbackContext context)
    {
        attacking = false;
    }

    private void slowPerformed(InputAction.CallbackContext context)
    {
        slowing = true;
    }

    private void attackPerformed(InputAction.CallbackContext context)
    {
        attacking = true;
    }

    public bool getAttack()
    {
        return attacking;
    }

    private void Update()
    {
        if(!pause)
            movement=moveAction.ReadValue<Vector2>();
        
        if(playerInput.actions["Pause"].WasPerformedThisFrame())
        {
            if(pause)
            {
                pause = false;
                Time.timeScale = 1;
                pauseMenu.SetActive(false);
                AudioListener.pause = false;
            }
            else
            {
                AudioListener.pause = true;
                pause = true;
                Time.timeScale = 0;
                pauseMenu.SetActive(true);
            }
        }
    }
}
