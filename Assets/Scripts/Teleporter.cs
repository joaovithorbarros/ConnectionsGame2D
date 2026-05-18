using UnityEngine;

public class TubeTeleporter : Interactable
{
    public Transform targetOutput;

    protected override void InteractAction()
    {
        if (targetOutput != null && player != null)
        {
            player.life -= 1;
            
            player.transform.position = targetOutput.position;
            
            player.StartCoroutine(player.StartInteractCooldown());
            
            if (iconE != null) iconE.SetActive(false);
        }
    }
}