using UnityEngine;

public class Interactable : MonoBehaviour
{
    public GameObject iconE;
    protected bool hasBeenInteracted = false;
    protected PlayerController player;
    protected bool isPlayerInside = false;

    void Start()
    {
        if (iconE != null) iconE.SetActive(false);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player = collision.GetComponent<PlayerController>();
            isPlayerInside = true;
            if (!hasBeenInteracted && iconE != null) iconE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = false;
            if (iconE != null) iconE.SetActive(false);
        }
    }

    protected virtual void Update()
    {
        if (isPlayerInside && !hasBeenInteracted && player != null)
        {
            if (Input.GetKeyDown(KeyCode.E) && player.canInteract)
            {
                InteractAction();
            }
        }
    }

    
    protected virtual void InteractAction()
    {
        
    }
}