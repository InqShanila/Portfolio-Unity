using UnityEngine;
using UnityEngine.InputSystem;

public class FreeFlyCamera : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float lookSensitivity = 0.1f;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private float upDownInput;
    private float speedBoost;

    private float rotationX;
    private float rotationY;

    // INPUT CALLBACKS
    public void OnMove(InputValue value) => moveInput = value.Get<Vector2>();
    public void OnLook(InputValue value) => lookInput = value.Get<Vector2>();
    public void OnUpDown(InputValue value) => upDownInput = value.Get<float>();
    public void OnSpeed(InputValue value) => speedBoost = value.Get<float>();

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Mouse look
        rotationX += lookInput.x * lookSensitivity;
        rotationY -= lookInput.y * lookSensitivity;
        rotationY = Mathf.Clamp(rotationY, -90f, 90f);

        transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);

        // Movement
        float speed = moveSpeed * (1f + speedBoost);

        Vector3 move =
            transform.right * moveInput.x +
            transform.forward * moveInput.y +
            transform.up * upDownInput;

        transform.position += move * speed * Time.deltaTime;
    }
}
