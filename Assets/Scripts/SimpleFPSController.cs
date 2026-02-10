using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleFPSController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float jumpHeight = 1.1f;
    [SerializeField] private Transform cameraPivot;

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;
    private bool cursorLocked = true;

    public void Setup(Transform pivot)
    {
        cameraPivot = pivot;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        LockCursor(true);
    }

    private void Update()
    {
        if (cameraPivot == null) return;
        HandleLook();
        HandleMove();
        HandleCursorToggleAndQuit();
    }

    private void HandleLook()
    {
        if (!cursorLocked) return;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        pitch = Mathf.Clamp(pitch - mouseY, -85f, 85f);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMove()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 move = (transform.right * x + transform.forward * z).normalized * moveSpeed;

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f;
            if (Input.GetButtonDown("Jump"))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);
    }

    private void HandleCursorToggleAndQuit()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        bool nextLocked = !cursorLocked;
        LockCursor(nextLocked);
#if !UNITY_EDITOR
        if (!nextLocked) Application.Quit();
#endif
    }

    private void LockCursor(bool shouldLock)
    {
        cursorLocked = shouldLock;
        Cursor.lockState = shouldLock ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !shouldLock;
    }
}
