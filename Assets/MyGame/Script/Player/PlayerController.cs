using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] public float moveSpeed = 5f;
    [SerializeField] public float jumpForce = 10f;
    [SerializeField] float gravity = -20f;

    [Header("Ground Check")]
    [SerializeField] float groundCheckRadius = 0.4f;
    [SerializeField] Vector3 groundCheckOffset;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float timedelay = 0.2f;
    [SerializeField] private MeeleFight playerHP;
    CharacterController characterController;
    Animator animator;

    float yVelocity;
    bool isJumping;
    bool wasGrounded;
    public bool isGrounded;
    bool isJumpingTriggered = false;
    MeeleFight MeeleFight;
    int maxNumberOfJump = 2;
    [SerializeField] float jumpPower;
    int _numberOfJump = 0;
    bool doubleJump;
    float fixedZ;
    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        MeeleFight = GetComponent<MeeleFight>();
        fixedZ = transform.position.z; // 🔒 lưu trục Z ban đầu
    }

    void Update()
    {
        if (MeeleFight.InAction)
        {
            animator.SetFloat("moveAmount", 0f);
            return;
        }

        if (!isGrounded && yVelocity < 0)
        {
            doubleJump = false;
        }

        HandleGroundCheck();
        if (!MeeleFight.InAction)
        {
            HandleMovement();
            HandleGravityAndJump();
            HandleAnimations();
        }

        // 🔒 KHÓA TRỤC Z
        LockZAxis();
    }

    void LockZAxis()
    {
        Vector3 pos = transform.position;
        pos.z = fixedZ; // ép về Z cố định
        transform.position = pos;
    }
    void HandleGroundCheck()
    {
        wasGrounded = isGrounded;
        isGrounded = Physics.CheckSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadius, groundLayer);

        // Nếu vừa tiếp đất
        if (!wasGrounded && isGrounded)
        {
            isJumping = false;
            yVelocity = -2f;
            _numberOfJump = 0;
            doubleJump = false;
            
        }
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        Vector3 move = new Vector3(-h, 0, 0);
        characterController.Move(move * moveSpeed * Time.deltaTime);
        
        // Lật hướng nhân vật
        if (h != 0)
        {
            Vector3 lookDir = h > 0 ? Vector3.left : Vector3.right;
            transform.rotation = Quaternion.LookRotation(lookDir);
           
        }

        animator.SetFloat("moveAmount", Mathf.Abs(h), 0.2f, Time.deltaTime);
    }

    void HandleGravityAndJump()
    {
        if(Input.GetButtonDown("Jump"))
        {
            AudioManager.Instance.PlaySFX("Jump");
            Debug.Log(_numberOfJump);
            if (!isGrounded && _numberOfJump >= maxNumberOfJump)
                return;
            if(_numberOfJump==0 && isGrounded)
            {
                isJumping = true;
                isJumpingTriggered = true;
                //animator.CrossFade("jump_up", 0.05f);
                yVelocity = jumpForce;
                _numberOfJump++;

            }
            else
            {
                doubleJump = true;
                isJumpingTriggered = true;
                yVelocity = jumpPower;
                _numberOfJump++;
            }
        }
        //if (Input.GetButtonDown("Jump") && isGrounded)
        //{
            
        //    isJumping = true;
        //    isJumpingTriggered = true;
        //    //animator.CrossFade("jump_up", 0.05f);
        //    yVelocity = jumpForce;
        //    //StartCoroutine(DelayedJump(timedelay))
        //    //;
        //}

        // Áp dụng trọng lực
        yVelocity += gravity * Time.deltaTime;
        Vector3 verticalVelocity = new Vector3(0, yVelocity, 0);
        characterController.Move(verticalVelocity * Time.deltaTime);
    }

    void HandleAnimations()
    {
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsJumping", isJumping);
        animator.SetBool("IsFalling", !isGrounded && yVelocity < 0);
        animator.SetFloat("yVelocity", yVelocity);
        animator.SetBool("doubleJump", doubleJump);
    }
    void ApplyJumpForce()
    {
        if (isJumpingTriggered && isGrounded)
        {
            yVelocity = jumpForce*Time.deltaTime;
            isJumpingTriggered = false;
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadius);
    }
    IEnumerator DelayedJump(float delay)
    {
        yield return new WaitForSeconds(delay);
        ApplyJumpForce();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ThornTrap")) 
        {
           
            MeeleFight playerHP = GetComponent<MeeleFight>();

            if (playerHP != null)
            {
                Debug.Log("Player dính bẫy");
                playerHP.TakeDamege(playerHP.Health);
                if (playerHP.Health <= 0)
                {
                    
                    playerHP.SendMessage("PlayDeatAnimation", SendMessageOptions.DontRequireReceiver);
                }
            }
            else
            {
                Debug.LogWarning("MeeleFight component chưa được gắn vào Player!");
            }
        }
    }
}
