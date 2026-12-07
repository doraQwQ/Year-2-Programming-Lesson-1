using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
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
    public float maxSpeed = 20f;
    private float rayLength = 0.67f;
    public LayerMask groundLayer;
    private Vector2 playerInput = Vector2.zero;
    public float xVelocity;
    public float yVelocity;
    public float terminalSpeed = 7f;
    public float coyoteTime=0.5f;
    public float decelTime = 1f;
    public float deceleration;
    public float dashSpeed = 3f;
    public float dashTimer = 0.5f;
    private float dashCooldown = 3.5f;
    private bool dashCool = false;
    private float dashFacing;
    private int jumpCount = 0;
    private bool changeState = false;
    private bool coroutineJump = false;
    public Coroutine CoyoteCoroutine;
    private FacingDirection PreviousFacing=FacingDirection.right;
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

        if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
            && IsGrounded()&&!isJumping)    //when no jumping,and is grounded player can jump
        {
            isJumping = true;
            jumpCount = 1;
            
        }
        if((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)&&
            IsGrounded||CoyoteCoroutine != null)
        {
            coroutineJump = true;
        }
        if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
            && !IsGrounded())//start timer in fixedUpdate to check ground situations    //check for coyote jump
        {                    //And double jump
            delayJump = true;
            jumpCount +=1;
        }
        if (Keyboard.current.rKey.wasPressedThisFrame && !dashCool)   //wait 3 second after dash to dash again
        {
            isDashing = true;
            dashCool = true;
        }
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            changeState = !changeState;
        }
        StateUpdate();
    }
    private void StateUpdate()
    {
        bool isWalking = IsWalking();
        bool isGrouded = IsGrounded();
        switch (currentVisualState)
        {
            case VisualState.idle://Swtich cases goes in the values that currentVisualState currently holds.
                //if charcter is in idle, do this. //and change the things if it ,matches the if statement
                if (isWalking)
                {
                    currentVisualState = VisualState.walk;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if (isGrouded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                break;
            case VisualState.walk:
              if(!isWalking){
                    currentVisualState = VisualState.idle;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if (!isGrouded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
            case VisualState.jump:
                if (isGrouded)
                {
                    if (isWalking)
                    {
                        currentVisualState = VisualState.walk;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                    else
                    {
                        currentVisualState = VisualState.idle;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                }
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {

        MovementUpdate(playerInput);

    }
    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 newVelocity)
    {
        if (changeState)
        {
            Vector2 temp = newVelocity;
            newVelocity = new Vector2(temp.y, temp.x);


        }
        if (playerInput.x != 0)
        {
            newVelocity.x += playerInput.x * accleration * Time.fixedDeltaTime;
        }
        else
        {   //decelerate
            float changeInX = Mathf.Sign(newVelocity.x) * deceleration * Time.fixedDeltaTime;
            
            
            if (Mathf.Abs(changeInX) > Mathf.Abs(newVelocity.x))
            {
                newVelocity.x = 0f;
            }
            else
            {
                newVelocity.x -= changeInX;
            }
               
            // calculate the new pos by having the current position - new position in another direciton
        }

        //if (gravity * Time.fixedDeltaTime < terminalSpeed)   //terminal velocity prevent falling speed over 
        //{
        //    newVelocity.y += gravity * Time.fixedDeltaTime;
        //}
        //else
        //{
        //    newVelocity.y += terminalSpeed * Time.fixedDeltaTime;
        //}
        if (newVelocity.y < -terminalSpeed)
        {
            newVelocity.y = terminalSpeed;
        }

        if (isJumping)  //jumping 
        {
            newVelocity.y = jumpVelocity;
            isJumping = false;
        }
        if(jumpCount==2)  //double jump height is smaller
        {
            print("doubleJump!!");
            newVelocity.y = jumpVelocity;
            jumpCount = 3;
            
        }
        if (IsGrounded())//reset jump count when player reach ground
        {
            jumpCount = 0;
        }
        if (delayJump)  //player reach ground within time
        {
            if (IsGrounded() && coyoteTime > 0)  //let player jump
            {
                isJumping = true;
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
            { 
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
                pos.y = 0;
                rigidbody.linearVelocity = pos;
                
            }                
            
        }
        if (dashCool)   //cooldown timer
        {
            dashCooldown -= Time.fixedDeltaTime;
        }
        if (dashCooldown <= 0)      //reset dash cooldown
        {
            dashCooldown = 3.5f;
            dashCool = false;
        }
        rigidbody.linearVelocity=newVelocity;
        xVelocity = rigidbody.linearVelocity.x;
        yVelocity = rigidbody.linearVelocity.y;
    }

    public bool IsWalking()
    {
        if (Keyboard.current.rightArrowKey.isPressed|| Keyboard.current.leftArrowKey.isPressed
            || Keyboard.current.dKey.isPressed|| Keyboard.current.aKey.isPressed)
        {
            //print("Yeahhh");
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
        if (IsGrounded()&& !(hitGroundLeft|| hitGroundRight)&&!isJumping) //compairs if the user was grounded and then
        {                                                   //the next monent it is not grounded.
            StartCoroutine(CoyoteCoroutine());              //Then start Coyote Time
        }
        if(!IsGrounded()&&hitGroundLeft&& hitGroundRight)
        {
            isJumping = false;
        }
        if (hitGroundLeft&& hitGroundRight)
        {
         
            return true;
        }
        else
        {
           
            return false;
        }
        
    }
    /*start when the player have just leave the ground 
     * 
     * 
     */
    IEnumerator CoyoteCoroutine()
    {//run the coroutine for that many seconds.
        yield return new WaitForSeconds(coyoteTime);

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
