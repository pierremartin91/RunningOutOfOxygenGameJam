using Unity.VisualScripting;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform _playerTransform;

    [Header("Camera Settings")]
    [SerializeField] float _height;
    [SerializeField] float _distanceFromPlayer;

    private void Update()
    {
        transform.position = new Vector3(
            _playerTransform.position.x, 
            _playerTransform.position.y + 
            _height, _playerTransform.position.z - 
            _distanceFromPlayer);
    }
}
