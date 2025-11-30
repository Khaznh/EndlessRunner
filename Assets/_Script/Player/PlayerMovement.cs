using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 10f;
    [SerializeField] private float swipeSpeed = 5f;
    [SerializeField] private float gravityForce = 10f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private int pos = 1; // 0, 1 ,2

    private float[] xPos = { -2.65f, 0, 2.65f };
    private Vector3 moveDir = Vector3.forward;
    private CharacterController characterController;
    private bool isJump = false;
    private float originalHeight = 2.16f;
    private float slideTime = 0.7f;
    private float slideTimer = 0f;
    private Vector3 originalCenter = new Vector3(0, 0, 0);
    private bool isDown = false;

    private Animator animator;

    private void Awake()
    {
        characterController = transform.parent.GetComponent<CharacterController>();
        animator = transform.parent.GetComponentInChildren<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleSwipeLeftRight();
        HandleMoveToward();
        HandleJump();
        HandleGravity();
        HandeMoveLeftRight();
        HandleDown();

        if (isDown)
        {
            slideTimer += Time.deltaTime;
            characterController.height = 1;
            characterController.center = new Vector3(0, -0.55f, 0);
        }

        if (slideTimer >= slideTime)
        {
            characterController.height = originalHeight;
            characterController.center = originalCenter;
            isDown = false;
            slideTimer = 0f;
            animator.SetBool("isSlide", false);
        }

        Move();
    }

    private void HandleMoveToward()
    {
        moveDir.z = playerSpeed;
    }

    private void HandeMoveLeftRight()
    {
        moveDir.x = (xPos[pos] - transform.parent.position.x) * swipeSpeed;
    }

    private void HandleGravity()
    {
        if (isJump)
        {
            moveDir.y -= gravityForce * Time.deltaTime;
        }
        else
        {
            moveDir.y = -1f;
        }
    }

    private void HandleJump()
    {
        if (SwipeManager.swipeUp && characterController.isGrounded)
        {
            moveDir.y = jumpForce;
            isJump = true;
        }
    }

    private void HandleDown()
    {
        if (SwipeManager.swipeDown)
        {

            if (isDown)
            {
                return;
            }

            isDown = true;
            animator.SetBool("isSlide", true);
        }
    }

    private void Move()
    {
        characterController.Move(moveDir * Time.deltaTime);
    }

    private void HandleSwipeLeftRight()
    {
        if (SwipeManager.swipeLeft)
        {
            if (pos == 0)
            {
                return;
            }
            
            pos--;
        }

        if (SwipeManager.swipeRight)
        {
            if (pos == 2)
            {
                return;
            }

            pos++;
        }
    }
}
