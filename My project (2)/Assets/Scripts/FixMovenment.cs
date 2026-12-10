using UnityEngine;
using UnityEngine.InputSystem;

public class FixMovenment : MonoBehaviour
{
    public Rigidbody2D playerRB;
    public float apexHeight;
    public float apexTime;
    private float gravity;
    private float initialJumpVelocity;
    public float maxSpeed;
    private bool wasJumping = false;
    private int jumpCount = 0;
    public float accelerationTime;
    public float acceleration;
    private FacingDirection PreviousFacing = FacingDirection.right;
    Vector3 currentVelocity;
    private Vector2 playerInput;
    public enum FacingDirection
    {
        left, right
    }

    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        gravity = -2 * apexHeight / (apexTime * apexTime);
        initialJumpVelocity = 2 * apexHeight / apexTime;
    }

    // Update is called once per frame
    void Update()
    {

        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.

        playerInput =Vector2.zero;//reset the input

        if (Keyboard.current.rightArrowKey.isPressed||Keyboard.current.dKey.isPressed)
        {
            print("Haaaa");
            playerInput.x= 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            playerInput.x =- 1f;
        }
        if ((Keyboard.current.upArrowKey.wasPressedThisFrame||Keyboard.current.spaceKey.wasPressedThisFrame)&&!wasJumping)
        {
            wasJumping = true;
            jumpCount += 1;
        }
    }
    private void FixedUpdate()  //using the physic system 
    {
        MovementUpdate(playerInput);
    }
    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 newVelocity = playerRB.linearVelocity;
        
        if (playerInput.x != 0)
        {
            //accelerate
            newVelocity.x += playerInput.x * acceleration * Time.fixedDeltaTime;
            print(newVelocity.x);
        }
        else
        {
            newVelocity.x = Mathf.MoveTowards(newVelocity.x, 0, acceleration * Time.fixedDeltaTime);
    
        }
        newVelocity.y += gravity * Time.fixedDeltaTime; //creating a pull everytime
        if (wasJumping)
        {
            newVelocity.y = initialJumpVelocity;
            wasJumping = false;
        }
        newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSpeed, maxSpeed);
        playerRB.linearVelocity = newVelocity;
    }

    public bool IsWalking()
    {
        return true;
    }
    public bool IsGrounded()
    {
        return true;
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
