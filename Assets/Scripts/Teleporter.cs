using UnityEngine;

public class TubeTeleporter : Interactable
{
    public Transform targetOutput;

    [Header("Settings for Teleporter")] 
    public WirePath connectedWire;
    public float travelSpeed = 12f;

    [Tooltip("Teleporter back")]
    public bool isReturnTeleporter;
    

    protected override void InteractAction()
    {
        if (connectedWire != null && Player != null && connectedWire.pathPoints.Length >= 2)
        {
            Player.life -= 1;
            foreach (Transform point in connectedWire.pathPoints)
            {
                if (point == null)
                {
                    Debug.LogError("There is an empty space in WirePath.");
                }
            }
            Player.TravelThroughWire(connectedWire.pathPoints, travelSpeed, isReturnTeleporter);
            
            if (iconE != null) iconE.SetActive(false);
        }
        else
        {
            Debug.LogWarning("WirePath not a link in the teleporter");
        }
    }
}