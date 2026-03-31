using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    public InputActionAsset InputActions;
    private InputAction moveInput;
    private InputAction jumpInput;

    private float moveDirection;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpingPower = 16f;
    [SerializeField] private float gravity = 0.8f;


    [SerializeField] private float HitstopTime = 0.1f;

    private bool isJumping;
    private bool wantsToEndJump = false;

    [SerializeField] private float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    [SerializeField] private float jumpBufferTime = 0.2f;
    private float jumpBufferCounter;

    [SerializeField] private float minJumpTime = 0.2f;
    private float minJumpCounter;

    [SerializeField] private float knockbackBufferTime = 0.2f;
    private float knockbackBufferCounter;

    private readonly float groundRadius = 0.2f;


    private Rigidbody2D rb;
    public SpriteRenderer sprite;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask parryLayer;

    public List<ParryObject> ParryList = new List<ParryObject>();
    public float pointsPerParry = 100f;
    public TextMeshProUGUI scoreText;
    public GameObject GameOverObject;
    public GameObject GameWinObject;
    public float score = 0f;
    public static Movement Instance;
    public static Animator animator;
    public Transform rightHand;
    public Transform leftHand;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        moveInput = InputSystem.actions.FindAction("Move");
        jumpInput = InputSystem.actions.FindAction("Jump");
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Update()
    {
        rb.gravityScale = gravity;
        moveDirection = Mathf.RoundToInt(moveInput.ReadValue<Vector2>().x);
        if (moveDirection < 0)
        {
            sprite.flipX = true;
            rightHand.localPosition = new Vector3(-0.5f, -0.5f, 0);
            leftHand.localPosition = new Vector3(0.5f, -0.5f, 0);
        }
        else if (moveDirection > 0)
        {
            sprite.flipX = false;
            rightHand.localPosition = new Vector3(0.5f, -0.5f, 0);
            leftHand.localPosition = new Vector3(-0.5f, -0.5f, 0);
        }

        if (IsGrounded())
        {
            animator.SetBool("Grounded", true);
            pointsPerParry = 100f;
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            animator.SetBool("Grounded", false);
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (jumpInput.WasPressedThisFrame())
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        minJumpCounter -= Time.deltaTime;
        knockbackBufferCounter -= Time.deltaTime;
        if (ParryList.Count != 0 && jumpBufferCounter > 0f && !isJumping && knockbackBufferCounter < 0f)
        {
            animator.SetTrigger("Jump");
            rb.gravityScale = 0;
            rb.linearVelocityY = 1f * jumpingPower;

            jumpBufferCounter = 0f;

            StartCoroutine(ParryCooldown());
            minJumpCounter = minJumpTime;
        }
        else if (coyoteTimeCounter > 0f && jumpBufferCounter > 0f && !isJumping && knockbackBufferCounter < 0f)
        {
            animator.SetTrigger("Jump");
            rb.gravityScale = 0;
            rb.linearVelocityY = jumpingPower;

            jumpBufferCounter = 0f;
            minJumpCounter = minJumpTime;

            StartCoroutine(JumpCooldown());
        }


        if (jumpInput.WasReleasedThisFrame())
        {
            wantsToEndJump = true;
        }
        if (wantsToEndJump && minJumpCounter < 0)
        {
            if (rb.linearVelocity.y > 0f)
            {
                rb.linearVelocityY = 0;
                rb.gravityScale = gravity;
                coyoteTimeCounter = 0f;
            }
            wantsToEndJump = false;
        }
    }

    private void FixedUpdate()
    {
        if (knockbackBufferCounter < 0f)
        {
            rb.linearVelocityX = Mathf.Lerp(rb.linearVelocityX, moveDirection * speed, 0.5f);
        }
    }

    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }
    public bool CanParry()
    {
        return Physics2D.OverlapBox(transform.position, transform.lossyScale, 0, parryLayer);
    }

    private IEnumerator JumpCooldown()
    {
        isJumping = true;
        yield return new WaitForSeconds(0.4f);
        isJumping = false;
    }
    private IEnumerator ParryCooldown()
    {
        for (int i = ParryList.Count - 1; i >= 0; i--)
        {
            ParryObject Parried = ParryList[i];
            if (Parried != null)
            {
                Parried.Parried();
                score += pointsPerParry;
                scoreText.text = "Score: " + score.ToString();
                pointsPerParry += 100f;
            }
        }
        StartCoroutine(HitStop());
        yield return new WaitForSeconds(0.5f);
        animator.SetBool("Parry", false);
    }

    public void AddForce(Vector3 direction, float forcespeed)
    {
        Vector2 TotalForce = ((direction) * forcespeed);
        rb.linearVelocity += TotalForce;
        knockbackBufferCounter = knockbackBufferTime;
    }
    public void NewGame()
    {
        SceneManager.LoadScene("Level1", LoadSceneMode.Single);
    }

   public IEnumerator HitStop()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(HitstopTime);
        Time.timeScale = 1f;
    }
}