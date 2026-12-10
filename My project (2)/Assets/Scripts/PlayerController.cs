using System.Collections;
using System.Collections.Generic;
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
    public Rigidbody2D rigidbody;
    public float speed = 7f;
    public float time = 2f;
    public float accleration=30f;
    public float damping = 6f;
    public float maxSpeed = 6f;
    private float rayLength = 0.67f;
    public LayerMask groundLayer;
    private Vector2 playerInput = Vector2.zero;
    public float xVelocity;
    public float yVelocity;
    public float terminalSpeed = 7f;
    public float coyoteTime=0.2f;
    private FacingDirection PreviousFacing=FacingDirection.right;
    public enum FacingDirection
    {
        left, right
    }

    // Start is called before the first frame update
    void Start()
    {
        //accleration = maxSpeed / time;
        gravity = -2 * apexHeight / (apexTime * apexTime);
        jumpVelocity = 2 * apexHeight / apexTime;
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
    }
    // Update is called once per frame
    void FixedUpdate()
    {

        
            MovementUpdate(playerInput);
        
    }

    private void MovementUpdate(Vector2 playerInput)
    {   //collision can affect linear velocity
        Vector2 newVelocity=rigidbody.linearVelocity;   
        if (playerInput.x != 0)
        {
            newVelocity.x += playerInput.x * accleration * Time.fixedDeltaTime;
       
        }
        else        //deceleration
        {
            newVelocity.x = Mathf.MoveTowards(newVelocity.x, 0f, damping *Time.fixedDeltaTime);
   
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
        if (delayJump)  //player reach ground within time
        {
            if(IsGrounded() && coyoteTime > 0)  //let player jump
            {
                isJumping = true;
              
                coyoteTime = 0.2f;
                delayJump = false;
            }
            coyoteTime -= Time.fixedDeltaTime;  
        }else if(delayJump && !IsGrounded() &&coyoteTime<=0)    //Player did not reach ground within time
        {
            coyoteTime = 0.2f;
            delayJump = false;
        }
        newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSpeed, maxSpeed);
        rigidbody.linearVelocity = newVelocity;

    }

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
