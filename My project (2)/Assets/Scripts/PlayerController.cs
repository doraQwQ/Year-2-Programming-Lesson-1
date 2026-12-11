using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float gravity;
    public float apexTime = 0.5f;
    public float apexHeight = 2f;
    public float jumpVelocity;
    bool isJumping = false;
    bool delayJump = false;
    bool dashCooldown = false;
    float dashCooldownTimer = 2f;
    public float dashTimer = 0.5f;
    public bool dash = false;
    int dashFacing;
    public Rigidbody2D rigidbody;
    public float speed = 7f;
    public float time = 2f;
    public float accleration=30f;
    public float deceleration;
    public float decelerationTime=0.5f;
    public float maxSpeed = 6f;
    private float rayLength = 0.67f;
    public LayerMask groundLayer;
    private Vector2 playerInput = Vector2.zero;
    public float xVelocity;
    public float yVelocity;
    public float terminalSpeed = 7f;
    public float coyoteTime=0.1f;
    public bool wrongState;
    public float jumpCount = 0f;
    private FacingDirection PreviousFacing=FacingDirection.right;
    public GameObject DashTrail;
    public enum FacingDirection
    {
        left, right
    }   
    public enum VisualState
    {
        idle, walk, jump, dash
    }
    private VisualState currentVisualState = VisualState.idle;
    public UnityEvent<VisualState> onVisualStateChange;

    // Start is called before the first frame update
    void Start()
    {
        accleration = maxSpeed / time;
        gravity = -2 * apexHeight / (apexTime * apexTime);
        jumpVelocity = 2 * apexHeight / apexTime;
        deceleration = maxSpeed / decelerationTime;
    }
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        playerInput = Vector2.zero;
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            playerInput.x = 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            playerInput.x =- 1f;
        }
        if (Keyboard.current.leftArrowKey.wasReleasedThisFrame && Keyboard.current.aKey.wasReleasedThisFrame)
        {
            playerInput.x = 0f;
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) //On the ground doing the first jump
        {
            if (jumpCount == 0 && IsGrounded())
            {
                isJumping = true;
                jumpCount += 1;
            }
            else if (jumpCount==1 && !IsGrounded())
            {
                delayJump = true;
                isJumping = true;
                jumpCount = 2;
            }
        }
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            wrongState = !wrongState;
        }
        if(Keyboard.current.eKey.wasPressedThisFrame && !dashCooldown && !dash)  //dash can only work once after 2s cooldown
        {
            if(Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            {
                dashFacing = 0;
            }else if(Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            {
                dashFacing = 1;
            }else if(Keyboard.current.spaceKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                dashFacing = 2;
            }else if(Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
            {
                dashFacing = 3;
            }else      //if player not pressing any input it defaults to left side
            {
                dashFacing = 1;
            }
            dashCooldown = true;
            dash = true;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
            MovementUpdate(playerInput);
    }
    //This function changes the player x and y position
    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 newVelocity)
    {
        if (wrongState) //flip the value of x and y 
        {
            Vector2 temp = newVelocity;
            newVelocity = new Vector2(temp.y, temp.x);


        }   
        if (playerInput.x != 0) //normal walking
        {
            newVelocity.x += playerInput.x * accleration * Time.fixedDeltaTime;
        }
        else                    //deceleration
        {
            newVelocity.x = Mathf.MoveTowards(newVelocity.x, 0f, deceleration * Time.fixedDeltaTime);

        }
        // Applying gravity
        if (!IsGrounded() || newVelocity.y > 0)
        {
            newVelocity.y += gravity * Time.fixedDeltaTime;
        }
        else
        {
            newVelocity.y = 0f;
        }

        if (gravity * Time.fixedDeltaTime < terminalSpeed)   //terminal velocity prevent falling speed over terminal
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
     
        if (IsGrounded()&&newVelocity.y<0)
        {
            jumpCount = 0;
        }
        if (IsGrounded())
        {
            coyoteTime = 0.1f;
        }
        if (delayJump)  //player reach ground within time
        {
            if (IsGrounded() && coyoteTime > 0)  //let player jump
            {
                isJumping = true;
                coyoteTime = 0.1f;
                delayJump = false;
            }
            coyoteTime -= Time.fixedDeltaTime;
            if (coyoteTime <= 0)    //Player did not reach ground within time
            {
                coyoteTime = 0.1f;
                delayJump = false;
            }
        }
        //else if (coyoteTime <= 0)    //Player did not reach ground within time
        //{
        //    coyoteTime = 0.1f;
        //    delayJump = false;
        //}
        //newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSpeed, maxSpeed);
        return newVelocity;
    }

    //This function handle the dash or other movenment like walking and jumping
    private void MovementUpdate(Vector2 playerInput)
    {   //collision can affect linear velocity
        Vector2 newVelocity=rigidbody.linearVelocity;   
        if (dash)   //player should get higher speed for 0.5s and lock screen facing and countdown
        {
            if (dashCooldownTimer > 0)
            {
                dashCooldownTimer -= Time.fixedDeltaTime;
            }
            else
            {
                DashTrail.transform.position = new Vector3(10,0,0); //hiding trail somewhere
                dashTimer = 0;
                dashCooldownTimer = 2f;
                dashCooldown = false;
                dash = false;

            }
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer > 0)
            {
                if (dashFacing == 1)      //Going Left 
                {
                    newVelocity.x += -2 * accleration * Time.fixedDeltaTime;
                    Vector3 newPos = transform.position;
                    DashTrail.transform.position = newPos+ new Vector3 (1,-0.16f,0);
                }
                else if (dashFacing == 0)       //Going Right
                {
                    newVelocity.x += 2 * accleration * Time.fixedDeltaTime;
                    Vector3 newPos = transform.position;
                    DashTrail.transform.position = newPos + new Vector3(1, -0.16f, 0);
                }
                else if (dashFacing == 2)        //Going upward
                {
                    newVelocity.y += 2 * accleration * Time.fixedDeltaTime;
                }
                else if (dashFacing == 3)      //Going downward
                {
                    newVelocity.y += -2 * accleration * Time.fixedDeltaTime;
                }
                
            }
        }
        else
        {
            newVelocity = WalkUpdate(playerInput, newVelocity);
        }
        xVelocity = newVelocity.x;
        yVelocity = newVelocity.y;
        rigidbody.linearVelocity = newVelocity;

    }
    private void StateUpdate()
    {
        bool isWalking = IsWalking();
        bool isGrouded = IsGrounded();

        //switch (currentVisualState)
        //{
        //    case VisualState.idle://Swtich cases goes in the values that currentVisualState currently holds.
        //        //if charcter is in idle, do this. //and change the things if it ,matches the if statement
        //        if (isWalking)
        //        {
        //            currentVisualState = VisualState.walk;
        //            onVisualStateChange.Invoke(currentVisualState);
        //        }
        //        if (isGrouded)
        //        {
        //            currentVisualState = VisualState.jump;
        //            onVisualStateChange.Invoke(currentVisualState);
        //        }
        //        break;
        //    case VisualState.walk:
        //        if (!isWalking)
        //        {
        //            currentVisualState = VisualState.idle;
        //            onVisualStateChange.Invoke(currentVisualState);
        //        }
        //        if (!isGrouded)
        //        {
        //            currentVisualState = VisualState.jump;
        //            onVisualStateChange.Invoke(currentVisualState);
        //        }
        //        break;
        //    case VisualState.jump:
        //        if (isGrouded)
        //        {
        //            if (isWalking)
        //            {
        //                currentVisualState = VisualState.walk;
        //                onVisualStateChange.Invoke(currentVisualState);
        //            }
        //            else
        //            {
        //                currentVisualState = VisualState.idle;
        //                onVisualStateChange.Invoke(currentVisualState);
        //            }
        //        }
        //        break;

        //}
    }

    //This function provide feedback for the walking visual 
    public bool IsWalking()
    {
        if (Keyboard.current.rightArrowKey.isPressed|| Keyboard.current.leftArrowKey.isPressed
            || Keyboard.current.dKey.isPressed|| Keyboard.current.aKey.isPressed)
        {
            return true;
        }
        else
        {
            return false;
        }
     
    }
    //This function checks if player is on ground
    public bool IsGrounded()
    {       //raycast should be close to hit box
        RaycastHit2D hitGroundLeft = Physics2D.Raycast(transform.position + new Vector3(-0.367f, 0,0),
            Vector2.down, rayLength, groundLayer);
        RaycastHit2D hitGroundRight = Physics2D.Raycast(transform.position + new Vector3(0.358f, 0,0),
            Vector2.down, rayLength, groundLayer);

        if (hitGroundLeft|| hitGroundRight)
        {
            return true;
        }
        else
        {
           
            return false;
        }   
        
    }
    //This function chaning the direction player is facing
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
