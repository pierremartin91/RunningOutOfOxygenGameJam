using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CharacterController _controller;
    [SerializeField] InputActionReference _moveInput;
    [SerializeField] InputActionReference _jumpInput;
    [SerializeField] Transform _groundCheckPos;

    [Header("Walking Settings")]
    public float MovementSpeed;
    public Vector3 MovementVelocity = Vector3.zero;

    [Header("Jump & Gravity Settings")]
    [SerializeField] float _gravity;
    [SerializeField] float _negativeGravity;
    [SerializeField] float _jumpHeight;
    [SerializeField] float _smooth;

    [Header("Raycast Settings")]
    [SerializeField] LayerMask _groundMask;
    float _radiusForCast = 0.5f;
    float _distanceForCast = 0.2f;
    bool _isGrounded = true;

    private void Awake()
    {
        _moveInput.action.performed += GetMovementInput;
        _moveInput.action.canceled += GetMovementInput;

        _jumpInput.action.performed += GetJumpInput;
        _jumpInput.action.canceled -= GetJumpInput;
    }

    private void Update()
    {
        Walking();
        Jumping();
    }

    private void Walking()
    {
        _controller.Move((MovementVelocity * MovementSpeed) * Time.deltaTime);
    }

    private void Jumping()
    {
        bool isHit = Physics.SphereCast(_groundCheckPos.position, _radiusForCast, Vector3.down, out RaycastHit hit, _distanceForCast, _groundMask);

        if (isHit)
            _isGrounded = true;
        else
            _isGrounded = false;

        if (!_isGrounded)
            _gravity -= _negativeGravity * Time.deltaTime;
        else
            _gravity = -5f;

        _controller.Move(Vector3.up * _gravity * Time.deltaTime);
    }

    private void GetMovementInput(InputAction.CallbackContext context)
    {
        MovementVelocity.x = _moveInput.action.ReadValue<Vector2>().x;
        MovementVelocity.z = _moveInput.action.ReadValue<Vector2>().y;
    }

    private void GetJumpInput(InputAction.CallbackContext context)
    {
        if (_isGrounded)
        {
            _gravity += _jumpHeight;
            _controller.Move(Vector3.up * _controller.height / _smooth);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_groundCheckPos.position, _radiusForCast);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_groundCheckPos.position + Vector3.down * _distanceForCast, _radiusForCast);
    }
}
