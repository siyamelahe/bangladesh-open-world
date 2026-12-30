using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Prototype player controller: keyboard on PC, optional on-screen joystick on mobile.
[RequireComponent(typeof(CharacterController))]
public class ThirdPersonPlayer : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4.5f;
    public float sprintSpeed = 7f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;
    public Transform cameraTransform;
    [Header("Mobile input (optional)")]
    public VirtualJoystick joystick;
    public bool sprintHeld;
    private CharacterController controller;
    private Vector3 verticalVelocity;
    private void Awake()
    {
        controller = GetComponent&lt;CharacterController&gt;();
        if (cameraTransform == null &amp;&amp; Camera.main != null) cameraTransform = Camera.main.transform;
    }
    private void Update()
    {
        Vector2 input = ReadKeyboardInput();
        if (joystick != null &amp;&amp; joystick.Input.sqrMagnitude &gt; 0.01f) input = joystick.Input;
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
        forward.y = 0f; right.y = 0f; forward.Normalize(); right.Normalize();
        Vector3 move = forward * input.y + right * input.x;
        if (move.sqrMagnitude &gt; 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        controller.Move(move * ((sprintHeld || ReadSprintKey()) ? sprintSpeed : moveSpeed) * Time.deltaTime);
        if (controller.isGrounded &amp;&amp; verticalVelocity.y &lt; 0f) verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
    private Vector2 ReadKeyboardInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return Vector2.zero;
        float x = 0f, y = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
        return new Vector2(x, y);
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
    }
    private bool ReadSprintKey()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &amp;&amp; (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed);
#else
        return Input.GetKey(KeyCode.LeftShift);
#endif
    }
    public void SetSprint(bool value) =&gt; sprintHeld = value;
}
