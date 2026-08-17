using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    public float forwardSpeed;
    public float maxSpeed;

    private int desiredLane = 1; // 0:left, 1:middle, 2:right
    public float laneDistance = 2.5f;
    public float laneMoveSpeed = 30f;

    public bool isGrounded;
    public LayerMask groundLayer;
    public Transform groundCheck;

    public float gravity = -12f;
    public float jumpHeight = 2;
    private Vector3 velocity;

    public Animator animator;
    private bool isSliding = false;
    private Coroutine slideCoroutine;

    public float slideDuration = 1.5f;

    bool toggle = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Time.timeScale = 1.2f;
    }

    private void FixedUpdate()
    {
        if (!PlayerManager.isGameStarted || PlayerManager.gameOver)
            return;

        if (toggle)
        {
            toggle = false;
            if (forwardSpeed < maxSpeed)
                forwardSpeed += 0.1f * Time.fixedDeltaTime;
        }
        else
        {
            toggle = true;
            if (Time.timeScale < 2f)
                Time.timeScale += 0.005f * Time.fixedDeltaTime;
        }
    }

    void Update()
    {
        if (!PlayerManager.isGameStarted || PlayerManager.gameOver)
            return;

        animator.SetBool("isGameStarted", true);

        isGrounded = Physics.CheckSphere(groundCheck.position, 0.17f, groundLayer);
        animator.SetBool("isGrounded", isGrounded);

        if (isGrounded && velocity.y < 0)
            velocity.y = -1f;

        if (isGrounded)
        {
            if (SwipeManager.swipeUp)
                Jump();

            if (SwipeManager.swipeDown && !isSliding)
                slideCoroutine = StartCoroutine(Slide());
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
            if (SwipeManager.swipeDown && !isSliding)
            {
                slideCoroutine = StartCoroutine(Slide());
                velocity.y = -10;
            }
        }

        if (SwipeManager.swipeRight)
        {
            desiredLane++;
            if (desiredLane == 3)
                desiredLane = 2;
        }
        if (SwipeManager.swipeLeft)
        {
            desiredLane--;
            if (desiredLane == -1)
                desiredLane = 0;
        }

        // Lane-ийн зорилтот X-руу хэт давалгүйгээр шилжих зайг тооцоолно
        float targetX = (desiredLane - 1) * laneDistance;
        float diffX = targetX - transform.position.x;
        float moveX;
        if (Mathf.Abs(diffX) < laneMoveSpeed * Time.deltaTime)
            moveX = diffX;
        else
            moveX = Mathf.Sign(diffX) * laneMoveSpeed * Time.deltaTime;

        // X (lane), Y (үсрэлт/gravity), Z (урагшлах) — гурвыг НЭГ Move()-д нэгтгэнэ
        Vector3 totalMove = new Vector3(moveX, velocity.y * Time.deltaTime, forwardSpeed * Time.deltaTime);
        controller.Move(totalMove);
    }

    private void Jump()
    {
        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        animator.SetBool("isSliding", false);
        animator.SetTrigger("jump");
        controller.center = Vector3.zero;
        controller.height = 2;
        isSliding = false;

        velocity.y = Mathf.Sqrt(jumpHeight * 2 * -gravity);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.tag == "Obstacle")
        {
            PlayerManager.gameOver = true;
        }
    }

    private IEnumerator Slide()
    {
        isSliding = true;
        animator.SetBool("isSliding", true);
        yield return new WaitForSeconds(0.25f / Time.timeScale);
        controller.center = new Vector3(0, -0.5f, 0);
        controller.height = 1;

        yield return new WaitForSeconds((slideDuration - 0.25f) / Time.timeScale);

        animator.SetBool("isSliding", false);
        controller.center = Vector3.zero;
        controller.height = 2;

        isSliding = false;
    }
}