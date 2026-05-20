using UnityEngine;

public class GridCamera : MonoBehaviour
{
    public float smoothSpeed = 5f;
    
    private Vector3 _targetPosition;
    private Transform _playerTransform;
    private bool _isFollowingPlayer;

    void Start()
    {
        _targetPosition = transform.position;
        _playerTransform = GameObject.FindWithTag("Player").transform;
    }

    void LateUpdate()
    {
        if (_playerTransform == null) return;

        if (_isFollowingPlayer)
        {
            _targetPosition = new Vector3(_playerTransform.position.x, _playerTransform.position.y, transform.position.z);
        }
        transform.position = Vector3.Lerp(transform.position, _targetPosition, smoothSpeed * Time.deltaTime);
    }
    
    public void MoveToPosition(Vector2 newPosition)
    {
        _targetPosition = new Vector3(newPosition.x, newPosition.y, transform.position.z);
    }

    public void MoveToRoomCenter(Vector2 roomPosition)
    {
        _isFollowingPlayer = false;
        _targetPosition = new Vector3(roomPosition.x, roomPosition.y, transform.position.z);
    }
    
    public void SetFollowingPlayer(bool follow)
    {
        _isFollowingPlayer  = follow;
    }
}