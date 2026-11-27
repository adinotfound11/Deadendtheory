using UnityEngine;

// walk look jump and crouch
public class PlayerMovement : MonoBehaviour
{
    public Transform playerCamera;
    public float walkSpeed = 5;
    public float crouchSpeed = 2.5f;
    public float jumpForce = 5;
    public float mouseSensitivity = 2;
    public float crouchHeight = 1;
    public float standHeight = 2;

    Rigidbody rb;
    CapsuleCollider capsule;
    float cameraTilt; // up and down look
    bool isCrouching;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        // lock mouse to the screen
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // do nothing when paused
        if (Time.timeScale == 0)
        {
            return;
        }

        Move();
        Look();
        Crouch();
    }

    void Move()
    {
        // slower when crouching
        float speed = walkSpeed;
        if (isCrouching)
        {
            speed = crouchSpeed;
        }

        // move where you are facing
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        Vector3 velocity = transform.TransformDirection(input) * speed;
        // keep y or gravity breaks
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        // jump only on the ground
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // a bit extra to reach the floor
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, capsule.height / 2 + 0.1f);
    }

    void Look()
    {
        // turn left and right
        transform.Rotate(0, Input.GetAxis("Mouse X") * mouseSensitivity, 0);

        // up and down but not too far
        cameraTilt -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        cameraTilt = Mathf.Clamp(cameraTilt, -90, 90);
        playerCamera.localRotation = Quaternion.Euler(cameraTilt, 0, 0);
    }

    void Crouch()
    {
        // ctrl to crouch or stand
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
        }

        // shrink or grow slowly
        if (isCrouching)
        {
            capsule.height = Mathf.Lerp(capsule.height, crouchHeight, Time.deltaTime * 5);
        }
        else
        {
            capsule.height = Mathf.Lerp(capsule.height, standHeight, Time.deltaTime * 5);
        }
    }
}
