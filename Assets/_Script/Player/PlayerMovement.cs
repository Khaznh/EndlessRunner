using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float playerSpeed = 15f;
    [SerializeField] private float playerSpeedMax = 35f;
    [SerializeField] private float playerSpeedIncrease = 0.1f;
    [SerializeField] private float swipeSpeed = 5f;
    [SerializeField] private float gravityForce = 10f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private int pos = 1; // 0, 1 ,2

    private float[] xPos = { -2.65f, 0, 2.65f };
    private Vector3 moveDir = Vector3.forward;
    private CharacterController characterController;
    private bool isJump = false;
    private float originalHeight = 2.16f;
    private float slideTime = 1f;
    private float slideTimer = 0f;
    private Vector3 originalCenter = new Vector3(0, 0, 0);
    private bool isDown = false;
    private bool isSpeedUp = false;
    private float scoreFloat = 0;

    private Animator animator;

    private void Awake()
    {
        characterController = transform.parent.GetComponent<CharacterController>();
        animator = transform.parent.GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        PlayerPowerUp.Instance.OnSpeed += HandleSpeedUp;
    }

    private void OnDisable()
    {
        PlayerPowerUp.Instance.OnSpeed -= HandleSpeedUp;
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

        if (SwipeManager.swipeDown && !characterController.isGrounded)
        {
            moveDir.y -= gravityForce;
        }

        HandleDown();

        Move();
        AddScore();
    }

    private void AddScore()
    {
        scoreFloat += (1f + playerSpeed * 0.1f) * Time.deltaTime;
        GamePlayManager.Instance.score = Mathf.FloorToInt(scoreFloat);
    }

    private void FixedUpdate()
    {
        if (playerSpeed <= playerSpeedMax)
        {
            playerSpeed += playerSpeedIncrease * Time.fixedDeltaTime;
        }
    }

    private void HandleSpeedUp(bool isSpeed)
    {
        isSpeedUp = isSpeed;
    }

    private void HandleMoveToward()
    {

        moveDir.z = playerSpeed;

        if (isSpeedUp)
        {
            moveDir.z = playerSpeed * PlayerPowerUp.Instance.speedStats.speedMultiplier;
        }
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
        if (SwipeManager.swipeDown && characterController.isGrounded)
        {
            if (!isDown)
            {
                isDown = true;
                slideTimer = 0f;

                characterController.height = 1f;
                characterController.center = new Vector3(0, -0.55f, 0);
                animator.SetBool("isSlide", true);
            }
        }

        if (isDown)
        {
            slideTimer += Time.deltaTime;

            if (slideTimer >= slideTime)
            {
                isDown = false;

                characterController.height = originalHeight;
                characterController.center = originalCenter;
                animator.SetBool("isSlide", false);
            }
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
