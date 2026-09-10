using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public sealed class NikilPlayerController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float turnSpeed = 400f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private Animator playerAnimator;

    private CharacterController characterController;
    private Vector2 moveInput;
    private float verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (playerAnimator == null)
        {
            playerAnimator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -0.1f;
        }

        transform.Rotate(0f, moveInput.x * turnSpeed * Time.deltaTime, 0f);
        verticalVelocity += Physics.gravity.y * Time.deltaTime;

        Vector3 velocity = transform.forward * (moveInput.y * moveSpeed);
        velocity.y = verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);

        if (playerAnimator != null)
        {
            playerAnimator.SetFloat(SpeedHash, Mathf.Abs(moveInput.y));
        }
    }

    private void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
    }

    private void OnJump()
    {
        if (characterController.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);
        }
    }

    private void OnDisable()
    {
        moveInput = Vector2.zero;

        if (playerAnimator != null)
            playerAnimator.SetFloat(SpeedHash, 0f);
    }
}
