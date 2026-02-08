using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player instance;

    public Transform _camera;
    public float lookSencitivity = 3f;
    public float speed = 15f;
    public float jumpForce = 5.5f;
    public float maxSpeed = 10f;
    public float groundDrag = 1f;

    private Rigidbody rb;
    private bool isGrounded;

    private void Awake()
    {
        instance = this;
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        transform.Rotate(0, Input.GetAxis("Mouse X") * lookSencitivity, 0);
        _camera.transform.Rotate(Input.GetAxis("Mouse Y") * -lookSencitivity, 0, 0);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        Vector3 moveDir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) moveDir += transform.forward;
        if (Input.GetKey(KeyCode.S)) moveDir -= transform.forward;
        if (Input.GetKey(KeyCode.A)) moveDir -= transform.right;
        if (Input.GetKey(KeyCode.D)) moveDir += transform.right;

        rb.AddForce(moveDir.normalized * speed, ForceMode.Force);

        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }

        rb.linearDamping = isGrounded ? groundDrag : 0f;
    }

    private void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
