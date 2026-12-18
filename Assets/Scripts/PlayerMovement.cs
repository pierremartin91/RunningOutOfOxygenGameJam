using TreeEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CharacterController _controller;
    [SerializeField] InputActionReference _moveInput;
    [SerializeField] InputActionReference _jumpInput;
    [SerializeField] InputActionReference _crouchInput;
    [SerializeField] Transform _groundCheckPos;

    [Header("Walking Settings")]
    [SerializeField] float _minMovementSpeed;
    [SerializeField] float _maxMovementSpeed;
    [SerializeField] float _acceleration;
    float _movementSpeed;
    Vector3 _movementVelocity = Vector3.zero;

    [Header("Jump & Gravity Settings")]
    [SerializeField] float _gravity;
    [SerializeField] float _downwardForce;
    [SerializeField] float _jumpHeight;
    [SerializeField] float _smooth;

    [Header("Crouch Settings")]
    [SerializeField] float _slowedSpeed;
    bool _isCrouched;
    float _originalHeight;
    Vector3 _originalCenter;
    float _originalSpeed;
    float _originalScale;

    [Header("Raycast Settings")]
    [SerializeField] LayerMask _groundMask;
    float _radiusForCast = 0.5f;
    float _distanceForCast = 0.2f;
    bool _isGrounded = true;

    private void Awake()
    {
        _movementSpeed = _minMovementSpeed;

        _originalSpeed = _movementSpeed;
        _originalHeight = _controller.height;
        _originalScale = transform.localScale.y;
        _originalCenter = _controller.center;


        _moveInput.action.performed += GetMovementInput;
        _moveInput.action.canceled += GetMovementInput;

        _jumpInput.action.performed += GetJumpInput;
        _jumpInput.action.canceled -= GetJumpInput;

        _crouchInput.action.performed += GetCrouchInput;
    }

    private void Update()
    {
        Walking();
        Jumping();
        Crouching();
        RotatePlayer();
    }

    private void Walking()
    {
        if (_movementSpeed <= _maxMovementSpeed)
            _movementSpeed += _acceleration * Time.deltaTime;

        _controller.Move((_movementVelocity * _movementSpeed) * Time.deltaTime);

        if (_movementVelocity == Vector3.zero)
            _movementSpeed = _minMovementSpeed;
    }

    private void Jumping()
    {
        bool isHit = Physics.SphereCast(_groundCheckPos.position, _radiusForCast, Vector3.down, out RaycastHit hit, _distanceForCast, _groundMask);

        if (isHit)
            _isGrounded = true;
        else
            _isGrounded = false;

        if (!_isGrounded)
            _gravity -= _downwardForce * Time.deltaTime;
        else
            _gravity = -5f;

        _controller.Move(Vector3.up * _gravity * Time.deltaTime);
    }

    private void Crouching()
    {
        if (_isCrouched)
        {
            _movementSpeed = 5.0f;
            _controller.height = 1.0f;
            //_controller.center = new Vector3(_controller.center.x, -0.5f, _controller.center.z);
            transform.localScale = new Vector3(transform.localScale.x, 0.3f, transform.localScale.z);
        }

        else
        {
            if (_crouchInput.action.WasPressedThisFrame() && !_isCrouched)
                _movementSpeed = _originalSpeed;

            _controller.height = _originalHeight;
            _controller.center = _originalCenter;
            transform.localScale = new Vector3(transform.localScale.x, _originalScale, transform.localScale.z);
        }
    }

    private void RotatePlayer()
    {
        Vector3 targetDirection = _movementVelocity;
        if (targetDirection == Vector3.zero)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);

        transform.rotation = targetRotation;
    }

    public bool IsPlayerCrouching()
    {
        return _isCrouched;
    }

    private void GetMovementInput(InputAction.CallbackContext context)
    {
        _movementVelocity.x = _moveInput.action.ReadValue<Vector2>().x;
        _movementVelocity.z = _moveInput.action.ReadValue<Vector2>().y;
    }

    private void GetJumpInput(InputAction.CallbackContext context)
    {
        if (_isGrounded)
        {
            _gravity += _jumpHeight;
            _controller.Move(Vector3.up * _controller.height / _smooth);
        }
    }

    private void GetCrouchInput(InputAction.CallbackContext context)
    {
        _isCrouched = !_isCrouched;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_groundCheckPos.position, _radiusForCast);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_groundCheckPos.position + Vector3.down * _distanceForCast, _radiusForCast);
    }
}
