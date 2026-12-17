using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    // The dragon sprite is drawn facing LEFT by default.
    // spriteDrawnFacingRight is kept for reference but ignored – logic is hardcoded below.

    [Header("Realistic Jump & Gravity")]
    public float jumpForce = 14.5f;
    public float baseGravity = 4f;
    public float fallGravityMultiplier = 1.65f;
    public float maxFallSpeed = -22f;

    [Header("Second Flip (Wing Deploy & Propel)")]
    public float wingPropelUpForce = 16f;
    public float wingPropelForwardBoost = 3.5f;
    public float flipDuration = 0.38f;
    public Sprite normalSprite;
    public Sprite wingDeployedSprite;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private float moveInput;
    private int jumpCount = 0;
    private bool isGrounded = false;
    // facingLeft = true  →  flipX = false  (natural sprite, left-facing)
    // facingLeft = false →  flipX = true   (flipped sprite, right-facing)
    private bool facingLeft = true;
    private bool isFlipping = false;

    // Procedural pixel-art wings
    private GameObject leftWingObj;
    private GameObject rightWingObj;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb != null)
        {
            rb.gravityScale = baseGravity;
            rb.linearDamping = 0f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        if (spriteRenderer != null && normalSprite == null)
        {
            normalSprite = spriteRenderer.sprite;
        }

        CreateProceduralWings();
    }

    private void Start()
    {
        // Sprite is drawn facing RIGHT — start idle facing right, no flip needed
        ApplyFacing(false);
    }

    private void Update()
    {
        moveInput = 0f;
        bool jumpPressed = false;
        bool jumpReleased = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                moveInput = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                moveInput = 1f;

            jumpPressed  = Keyboard.current.spaceKey.wasPressedThisFrame
                        || Keyboard.current.wKey.wasPressedThisFrame
                        || Keyboard.current.upArrowKey.wasPressedThisFrame;
            jumpReleased = Keyboard.current.spaceKey.wasReleasedThisFrame
                        || Keyboard.current.wKey.wasReleasedThisFrame
                        || Keyboard.current.upArrowKey.wasReleasedThisFrame;
        }
        else
        {
            moveInput    = Input.GetAxisRaw("Horizontal");
            jumpPressed  = Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space);
            jumpReleased = Input.GetButtonUp("Jump")   || Input.GetKeyUp(KeyCode.Space);
        }

        // Sprite is drawn facing LEFT by default.
        // Moving left  (moveInput < 0) → face left  → flipX = false
        // Moving right (moveInput > 0) → face right → flipX = true
        if (moveInput < -0.01f && !facingLeft)
            ApplyFacing(true);
        else if (moveInput > 0.01f && facingLeft)
            ApplyFacing(false);

        // ── Jumping ──────────────────────────────────────────────────────
        if (jumpPressed && rb != null)
        {
            if (isGrounded || jumpCount == 0)
            {
                isGrounded = false;
                jumpCount  = 1;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (jumpCount == 1)
            {
                jumpCount = 2;
                float dir = facingLeft ? -1f : 1f;
                rb.linearVelocity = new Vector2(
                    (moveInput != 0 ? moveInput * moveSpeed : 0f) + (dir * wingPropelForwardBoost),
                    wingPropelUpForce);
                StopAllCoroutines();
                StartCoroutine(SecondFlipWingPropelRoutine());
            }
        }

        // Short hop
        if (jumpReleased && rb != null && jumpCount == 1 && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.55f);

        // Gravity
        if (rb != null)
        {
            if (rb.linearVelocity.y < -0.1f)
            {
                rb.gravityScale = baseGravity * fallGravityMultiplier;
                if (rb.linearVelocity.y < maxFallSpeed)
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
            }
            else
            {
                rb.gravityScale = baseGravity;
            }
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        if (!isFlipping)
        {
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            float boost   = facingLeft ? -wingPropelForwardBoost : wingPropelForwardBoost;
            float targetX = moveInput != 0 ? (moveInput * moveSpeed) + (boost * 0.5f) : rb.linearVelocity.x;
            rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);
        }
    }

    // ── Core facing helper ───────────────────────────────────────────────
    // Sprite is drawn FACING RIGHT by default.
    //   faceLeft = false → show natural sprite  → flipX = false (faces right)
    //   faceLeft = true  → show flipped sprite  → flipX = true  (faces left)
    private void ApplyFacing(bool faceLeft)
    {
        facingLeft = faceLeft;
        if (spriteRenderer != null)
            spriteRenderer.flipX = faceLeft;
    }

    // ── Wing-propel coroutine ────────────────────────────────────────────
    private IEnumerator SecondFlipWingPropelRoutine()
    {
        isFlipping = true;

        if (wingDeployedSprite != null && spriteRenderer != null)
            spriteRenderer.sprite = wingDeployedSprite;
        SetWingsVisible(true);

        float elapsed    = 0f;
        float spinTarget = facingLeft ? 360f : -360f;

        while (elapsed < flipDuration)
        {
            elapsed += Time.deltaTime;
            float t            = elapsed / flipDuration;
            float currentAngle = Mathf.Lerp(0f, spinTarget, t);
            transform.rotation = Quaternion.Euler(0f, 0f, currentAngle);

            float flapAngle = Mathf.Sin(t * Mathf.PI * 4f) * 35f;
            if (leftWingObj  != null) leftWingObj .transform.localRotation = Quaternion.Euler(0f, 0f,  25f + flapAngle);
            if (rightWingObj != null) rightWingObj.transform.localRotation = Quaternion.Euler(0f, 0f, -25f - flapAngle);

            yield return null;
        }

        transform.rotation = Quaternion.identity;
        isFlipping         = false;

        yield return new WaitForSeconds(0.25f);
        if (!isFlipping)
        {
            SetWingsVisible(false);
            if (normalSprite != null && spriteRenderer != null)
                spriteRenderer.sprite = normalSprite;
        }
    }

    // ── Coin pickup backup ───────────────────────────────────────────────
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<TriggerColider>() == null &&
            (other.CompareTag("Coin") || other.gameObject.name.ToLower().Contains("coin")))
        {
            TriggerColider.totalCoins++;
            Debug.Log("Coin picked up! Total coins: " + TriggerColider.totalCoins);
            Destroy(other.gameObject);
        }
    }

    // ── Ground detection ─────────────────────────────────────────────────
    private void OnCollisionEnter2D(Collision2D collision)  => CheckGrounded(collision);
    private void OnCollisionStay2D (Collision2D collision)  => CheckGrounded(collision);

    private void CheckGrounded(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f && rb.linearVelocity.y <= 0.1f)
            {
                isGrounded = true;
                jumpCount  = 0;
                SetWingsVisible(false);
                if (normalSprite != null && spriteRenderer != null)
                    spriteRenderer.sprite = normalSprite;
                break;
            }
        }
    }

    private void SetWingsVisible(bool visible)
    {
        if (leftWingObj  != null) leftWingObj .SetActive(visible);
        if (rightWingObj != null) rightWingObj.SetActive(visible);
    }

    // ── Procedural pixel-art wings ───────────────────────────────────────
    private void CreateProceduralWings()
    {
        int        size = 16;
        Texture2D  tex  = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode  = FilterMode.Point;

        Color clear          = new Color(0,     0,     0,    0);
        Color outline        = new Color(0.25f, 0.05f, 0.05f, 1f);
        Color frameRed       = new Color(0.88f, 0.20f, 0.15f, 1f);
        Color membraneOrange = new Color(0.98f, 0.55f, 0.18f, 1f);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, clear);

        for (int x = 2; x < 15; x++)
        {
            int topY    = Mathf.Clamp(14 - (x - 2) / 3, 8, 14);
            int bottomY = Mathf.Clamp(4 + ((x * 7) % 4), 3, 8);
            for (int y = bottomY; y <= topY; y++)
            {
                if      (y == topY || y == topY - 1) tex.SetPixel(x, y, frameRed);
                else if (y == bottomY || x == 14)    tex.SetPixel(x, y, outline);
                else                                 tex.SetPixel(x, y, membraneOrange);
            }
        }
        tex.Apply();

        Sprite wingLeftSprite  = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(1f, 0.5f), 24f);
        Sprite wingRightSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(1f, 0.5f), 24f);

        int baseOrder = spriteRenderer != null ? spriteRenderer.sortingOrder : 1;

        leftWingObj = new GameObject("DragonWing_Left");
        leftWingObj.transform.SetParent(transform, false);
        leftWingObj.transform.localPosition = new Vector3(-0.15f, 0.1f, 0f);
        SpriteRenderer srL = leftWingObj.AddComponent<SpriteRenderer>();
        srL.sprite       = wingLeftSprite;
        srL.sortingOrder = baseOrder - 1;

        rightWingObj = new GameObject("DragonWing_Right");
        rightWingObj.transform.SetParent(transform, false);
        rightWingObj.transform.localPosition = new Vector3(0.15f, 0.1f, 0f);
        rightWingObj.transform.localScale    = new Vector3(-1f, 1f, 1f);
        SpriteRenderer srR = rightWingObj.AddComponent<SpriteRenderer>();
        srR.sprite       = wingRightSprite;
        srR.sortingOrder = baseOrder - 1;

        SetWingsVisible(false);
    }
}
