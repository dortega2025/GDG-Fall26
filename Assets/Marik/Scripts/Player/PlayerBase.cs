using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Cinemachine.SplineAutoDolly;

public class PlayerBase : MonoBehaviour
{
    [Header("ShootSettings")]
    [SerializeField] private GameObject playerGun;
    private bool standeredFireHeld = false;
    private PlayerGunBase playerGunScript;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float jumpCount = 0;
    [SerializeField] private float jumpMAX = 2;
    private bool pauseMovement;

    [Header("Dash Settings")]
    [SerializeField] private float dashPower = 24f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private GameObject Squish;
    [SerializeField] private float SquishAmount;
    [SerializeField] private float SquishMax;
    private float SquishScaleX;
    private float SquishScaleY;


    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Sprite Handling")]
    private bool IsFacingRight = true;
    private SpriteRenderer sprRen;

    [Header("Health and Damage and Stuff")]
    [SerializeField] private float maxHealth;
    [SerializeField] private float defence;
    [SerializeField] private Health health; //temp to handle damage
    
    private Rigidbody2D rb;
    public Vector2 moveInput;

    
    // Dash state tracking
    private bool canDash = true;
    private bool isDashing;
    private float lastFacingDirection = 1f; 

    //Other
    private float normSpeed;
    private Vector2 rJoyStickVector = new Vector2(0,0);

    void Start()
    {
        UpdateHealthScript();

        sprRen = GetComponent<SpriteRenderer>();

        normSpeed = speed;

        SquishScaleX = Squish.transform.localScale.x;
        SquishScaleY = Squish.transform.localScale.y;
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        jumpCount = jumpMAX;
        GlobalAmmo.handgunAmmoCount = GlobalAmmo.handgunAmmoCountMax;
    }

    void FixedUpdate()
    {
        StanderedFireHeldUpdate();
        // Stop normal movement physics if the player is currently dashing
        if (isDashing) return;

        // Normal movement
        if (!pauseMovement) 
        {
            float Xspeed = rb.linearVelocityX;

            if (Xspeed > speed)
            {
                if (moveInput.x == -1) rb.linearVelocityX -= speed;
                rb.linearVelocityX --;
            }
            else if (Mathf.Abs(Xspeed) > speed)
            {
                if (moveInput.x == 1) rb.linearVelocityX += speed;
                rb.linearVelocityX ++;
            }
            else
            {
                if (moveInput.x == 0) rb.linearVelocityX = 0;
                else rb.linearVelocityX = moveInput.x * speed;
            }
        }//{rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);}
    
        if (IsGrounded())
        {
            jumpCount = jumpMAX;
        }

        TurnCheck();
    }

    ///Movement
    // Handles WASD / Left Stick Left and Right
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        
        // Track the last direction the player moved so they can dash 
        // even if they standing still when they press the dash button.
        if (moveInput.x != 0)
        {
            lastFacingDirection = Mathf.Sign(moveInput.x);
        }
    }
    // Handles the Space Key / Jump Button Action
    public void Jump(InputAction.CallbackContext context)
    {
        if (pauseMovement) {return;}
         // 1. ONLY trigger when the button is first pressed down
        if (!context.started) return;

        // 2. Prevent jumping while actively dashing
        if (isDashing) return;

        // 3. Check if the player has available jumps left
        if (IsGrounded() || jumpCount > 0)
        {
            // If they are mid-air and jumping for the first time, consume an extra jump charge
            if (!IsGrounded() && jumpCount == jumpMAX)
            {
                Debug.Log("Extra Jump Consumed");
                jumpCount--; 
            }

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount--;
            Debug.Log("Jump Consumed");
        }
    
    }
    //Handles the Dash Button Action
    public void Dash(InputAction.CallbackContext context)
    {
        if (pauseMovement) {return;}
        // Trigger the dash only when the button is first pressed down
        if (context.performed) Debug.Log("Dash Button Pressed"); 
        if (context.performed && canDash)
        {
            StartCoroutine(PerformDash());
            Debug.Log("PerformDashTriggered");
        }
    }
    // Coroutine to handle the dash burst safely outside FixedUpdate
    private IEnumerator PerformDash()
    {
        Debug.Log("PerformDash Executed");
        canDash = false;
        isDashing = true;
      
        // Remember the regular gravity setting so we can restore it later
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f; // Turn off gravity so the player doesn't dip downwards mid-dash

        // Determine dash direction (uses current input, falls back to last faced direction)
        float dashDirection = moveInput.x != 0 ? Mathf.Sign(moveInput.x) : lastFacingDirection;

        // Apply sudden burst velocity horizontally, locking vertical movement entirely
        rb.linearVelocity = new Vector2(dashDirection * dashPower, 0f);

        // Wait out the duration of the dash
        yield return new WaitForSeconds(dashTime);

        // Restore normal physics states
        rb.gravityScale = originalGravity;
        isDashing = false;

        // Enforce the cooldown before letting them dash again
        yield return new WaitForSeconds(dashCooldown);
        Debug.Log("Dash Reset (Cooldown)");
        canDash = true;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private void TurnCheck()
    {
        if (lastFacingDirection > 0 && !IsFacingRight) IsFacingRight = true;
        else if (lastFacingDirection < 0 && IsFacingRight) IsFacingRight = false;

        if (IsFacingRight)
        {
            sprRen.flipX = false;
        }
        else
        {
            sprRen.flipX = true;
        }
    }
    
    ///Gun Control
    public void StanderedFire(InputAction.CallbackContext context)
    {
        if (context.performed) {
            playerGunScript.Fire();
            standeredFireHeld = true;
        }
        if (context.canceled) {standeredFireHeld = false;}
    }

    public void AltFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            playerGunScript.AltFire();
        }
    }

    public void Reload(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            playerGunScript.Reload();
        }
    }

    public void StanderedFireHeldUpdate()
    {
        playerGunScript.HoldFire(standeredFireHeld);
        if (standeredFireHeld) Debug.Log("Player Is Holding");
    }

    public void RightJoyStick(InputAction.CallbackContext context)
    {
        try 
        {
            rJoyStickVector = context.ReadValue<Vector2>();
            if (Vector2.Distance(rJoyStickVector, Vector2.zero) > .05) playerGunScript.aimingByMouseCursor = false;
        }
        catch{}
    }
    public Vector2 GetRightJoystickVector()
    {
        return rJoyStickVector;
    }

    ///Other
    public void InintMovePause()
    {
        speed = 0;
        rb.linearVelocityX = 0;
        pauseMovement = true;
    }

    public void UnpauseMovement()
    {
        speed = normSpeed;
        pauseMovement = false;
    }

    public bool GetMovementPauseState()
    {
        return pauseMovement;
    }

    public bool IsPlayerFacingRight()
    {
        return IsFacingRight;
    }

    public bool IsGoundedPub()
    {
        return IsGrounded();
    }

    public void SetWeapon(GameObject newWeapon)
    {
        if (playerGun != null && playerGun != newWeapon) Destroy(playerGun);

        newWeapon.transform.position = transform.position;
        newWeapon.transform.SetParent(transform);
        
        playerGun = newWeapon;
        playerGunScript = playerGun.GetComponent<PlayerGunBase>();
    }

    public void UpdateHealthScript()
    {
        GameObject healthObj = GameObject.Find("HealthLogic");
        Health healthScr = healthObj.GetComponent<Health>();
        healthScr.maxHealth = maxHealth;
        healthScr.Def = defence;
        healthScr.UpdateHeathCap();
    }
}