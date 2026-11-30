using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _torqueForce;
    [SerializeField] private Rigidbody _ballRigidbody;
    [SerializeField] private Rigidbody _playerRigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jump;
    [SerializeField] private float _mouseSensitivity;

    private Transform _cameraTrans;
    private float _rotationX;
    private float _rotationY;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _cameraTrans = Camera.main.transform;

        if (_playerRigidbody != null)
        {
            _playerRigidbody.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Rotates the player based on where the mouse is pointed.
        // You don't need to change this code.
        float mouseY = Input.GetAxis("Mouse Y");
        _rotationY += mouseY * _mouseSensitivity;
        _rotationY = Mathf.Clamp(_rotationY, -60.0f, 60.0f);

        float mouseX = Input.GetAxis("Mouse X");
        _rotationX += mouseX * _mouseSensitivity;

        _cameraTrans.localEulerAngles = new Vector3(-_rotationY, 0, 0);
        transform.localEulerAngles = new Vector3(0, _rotationX, 0);

        // Code the player's left/right movement and jump using the veritcal
        //      and horizontal input.
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        Rigidbody playerRigidbody = _playerRigidbody != null ? _playerRigidbody : _ballRigidbody;
        if (playerRigidbody != null)
        {
            float groundDistance = 0.1f;
            if (playerRigidbody.TryGetComponent(out SphereCollider ballCollider))
            {
                groundDistance += ballCollider.radius * Mathf.Max(
                    ballCollider.transform.lossyScale.x,
                    ballCollider.transform.lossyScale.y,
                    ballCollider.transform.lossyScale.z
                );
            }
            _isGrounded = Physics.Raycast(
                playerRigidbody.position,
                Vector3.down,
                groundDistance
            );

            Vector3 moveDirection = (transform.right * horizontal +
                transform.forward * vertical).normalized;
            Vector3 velocity = playerRigidbody.linearVelocity;
            float verticalVelocity = _isGrounded ? 0.0f : velocity.y;
            playerRigidbody.linearVelocity = new Vector3(
                moveDirection.x * _moveSpeed,
                verticalVelocity,
                moveDirection.z * _moveSpeed
            );

            if (Input.GetButtonDown("Jump") && _isGrounded)
            {
                playerRigidbody.AddForce(Vector3.up * _jump, ForceMode.VelocityChange);
                _isGrounded = false;
            }
        }

        // This rotates the ball as you move.
        // You don't need to change this code.
        _ballRigidbody.AddTorque((
            ((horizontal + mouseX * _mouseSensitivity) * transform.forward) +
            (vertical * transform.right))
            * _torqueForce
        );
    }

    // ------------------------------------------------------------------------
    // Utilize a COLLISION method to prevent the player from double jumping.
    // The player should only be able to jump after making contact with the ground.
    private void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                _isGrounded = true;
                break;
            }
        }
    }
}
