using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    private GridCamera _cameraGrid;

    void Start()
    {
        _cameraGrid = Object.FindAnyObjectByType<GridCamera>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (_cameraGrid != null)
            {
                _cameraGrid.MoveToRoomCenter(transform.position);
            }
        }
    }
}