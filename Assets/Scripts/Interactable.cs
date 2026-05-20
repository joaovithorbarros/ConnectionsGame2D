using UnityEngine;

public class Interactable : MonoBehaviour
{
    public GameObject iconE;
    protected bool HasBeenInteracted;
    protected PlayerController Player;
    protected bool IsPlayerInside;

    void Start()
    {
        if (iconE != null) iconE.SetActive(false);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player = collision.GetComponent<PlayerController>();
            IsPlayerInside = true;
            if (!HasBeenInteracted && iconE != null) iconE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            IsPlayerInside = false;
            if (iconE != null) iconE.SetActive(false);
        }
    }

    protected virtual void Update()
    {
        if (IsPlayerInside && !HasBeenInteracted && Player != null)
        {
            if (Input.GetKeyDown(KeyCode.E) && Player.canInteract)
            {
                InteractAction();
            }
        }
    }

    
    protected virtual void InteractAction()
    {
        
    }
}