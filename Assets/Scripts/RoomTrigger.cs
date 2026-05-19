using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    private GridCamera cameraGrid;

    void Start()
    {
        cameraGrid = Object.FindFirstObjectByType<GridCamera>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (cameraGrid != null)
            {
                cameraGrid.MoveToPosition(transform.position);
            }
        }
    }
}