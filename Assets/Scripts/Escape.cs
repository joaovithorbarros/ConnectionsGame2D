using UnityEngine;

public class Escape : Interactable
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameController.Instance.plrHaveKey)
            {
                Debug.Log("YOU GET KEY");
            }
        }
    }
}
