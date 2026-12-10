using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float gravity;
    public float apexTime = 0.5f;
    public float apexHeight = 2f;
    private float jumpVelocity;
    bool isJumping = false;
    bool delayJump = false;
    public Rigidbody2D rigidbody;
    public float speed = 7f;
    public float time = 2f;
    public float accleration;
    public float damping = 6f;
    public float maxSpeed = 50f;
    private float rayLength = 0.67f;
    public LayerMask groundLayer;
    private Vector2 playerInput = Vector2.zero;
    public float xVelocity;
    public float yVelocity;
    public float terminalSpeed = 7f;
    public float coyoteTime=0.5f;
    public float decelTime = 0.5f;
    public float deceleration;
    public float dashSpeed = 1f;
    public float dashTimer = 0.5f;
    private float dashFacing;
    private FacingDirection PreviousFacing=FacingDirection.right;
    public enum FacingDirection
    {
        left, right
    }

    public enum MoveState
    {
        idle, walk, jump, dash
    }
    private MoveState currentMoveState = MoveState.idle;
    public bool isDashing = false;
    // Start is called before the first frame update
    void Start()
    {
        accleration = maxSpeed / time;
        gravity = -2 * apexHeight / (apexTime * apexTime);
        jumpVelocity = 2 * apexHeight / apexTime;
        deceleration = maxSpeed / decelTime;
    }
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        playerInput.x = 0f;
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            playerInput.x = 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            playerInput.x = -1f;
        }
        
        if ((Keyboard.current.spaceKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            && IsGrounded())
        {
            isJumping = true;
        }
        if ((Keyboard.current.spaceKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            && !IsGrounded())//start timer in fixedUpdate to check ground situations
        {
            delayJump = true;
        }
        if (Keyboard.current.rKey.isPressed)
        {
            isDashing = true;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {     
       
        MovementUpdate(playerInput);
    }
    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 newVelocity)
    {
        
        if (playerInput.x != 0)
        {
            newVelocity.x += playerInput.x * accleration * Time.fixedDeltaTime;
        }
        else
        {   //decelerate
            //newVelocity.x = Mathf.MoveTowards(newVelocity.x, 0f, damping *Time.deltaTime);
            print("decelerate");
            float changeInX = Mathf.Sign(newVelocity.x) * deceleration * Time.fixedDeltaTime;
            if (changeInX > newVelocity.x)
            {
                newVelocity.x = 0f;
            }
            else
            {
                newVelocity.x -= changeInX;
            }
            // calculate the new pos by having the current position - new position in another direciton
        }

        xVelocity = playerInput.x;
        yVelocity = rigidbody.linearVelocity.y;
        if (gravity * Time.fixedDeltaTime < terminalSpeed)   //terminal velocity prevent falling speed over 
        {
            newVelocity.y += gravity * Time.fixedDeltaTime;
        }
        else
        {
            newVelocity.y += terminalSpeed * Time.fixedDeltaTime;
        }


        if (isJumping)  //jumping 
        {
            newVelocity.y = jumpVelocity;
            isJumping = false;
        }
        if (delayJump)  //player reach ground within time
        {
            if (IsGrounded() && coyoteTime > 0)  //let player jump
            {
                isJumping = true;
                print(delayJump);
                coyoteTime = 0.5f;
                delayJump = false;
            }
            coyoteTime -= Time.fixedDeltaTime;
        }
        else if (delayJump && !IsGrounded() && coyoteTime <= 0)    //Player did not reach ground within time
        {
            coyoteTime = 0.5f;
            delayJump = false;
        }
        //newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSpeed, maxSpeed);
        return newVelocity;
    }
    private void MovementUpdate(Vector2 playerInput)
    {   //collision can affect linear velocity
        Vector2 newVelocity=rigidbody.linearVelocity;
        if (!isDashing)
        {
            newVelocity = WalkUpdate(playerInput, newVelocity);
        }
        else//Two or three times faster than normal walking
        {
            if (dashTimer <= 0)//reset value
            {
                dashTimer = 0.5f;
                isDashing = false;
            }else
            {   //prevent player keep pressing r and also add a timer cooldown
                Vector2 pos = rigidbody.linearVelocity;
                if (dashFacing == 1)  //1 is right/ 0 is left
                {
                    pos.x += dashSpeed * Time.deltaTime;
                }
                else if (dashFacing == 0)
                {
                    pos.x -= dashSpeed * Time.deltaTime;
                }
                dashTimer -= Time.deltaTime;
                rigidbody.linearVelocity = pos;
            }

            
        }
        rigidbody.linearVelocity=newVelocity;
    }

    public bool IsWalking()
    {
        if (Keyboard.current.rightArrowKey.isPressed|| Keyboard.current.leftArrowKey.isPressed
            || Keyboard.current.dKey.isPressed|| Keyboard.current.aKey.isPressed)
        {
            print("Yeahhh");
            return true;
        }
        else
        {
            return false;
        }
     
    }
    public bool IsGrounded()
    {
        RaycastHit2D hitGroundLeft = Physics2D.Raycast(transform.position + new Vector3(-0.2f, 0,0),
            Vector3.down, rayLength, groundLayer);
        RaycastHit2D hitGroundRight = Physics2D.Raycast(transform.position + new Vector3(0.2f, 0,0),
            Vector3.down, rayLength, groundLayer);
       
        if (hitGroundLeft&& hitGroundRight)
        {
         
            return true;
        }
        else
        {
           
            return false;
        }   
        
    }

    public FacingDirection GetFacingDirection()
    {  
        //tried linear velocity, but fails.
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            PreviousFacing = FacingDirection.right;
        }
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            PreviousFacing = FacingDirection.left;
        }
        return PreviousFacing;
    }
}
