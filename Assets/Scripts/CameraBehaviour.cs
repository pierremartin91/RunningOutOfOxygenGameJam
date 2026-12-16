using Unity.VisualScripting;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform _playerTransform;

    [Header("Camera Settings")]
    [SerializeField] float _camHeight;
    [SerializeField] float _camDistanceFromPlayer;

    private void Update()
    {
        transform.position = new Vector3(_playerTransform.position.x, _playerTransform.position.y + _camHeight, _playerTransform.position.z - _camDistanceFromPlayer);
    }
}
