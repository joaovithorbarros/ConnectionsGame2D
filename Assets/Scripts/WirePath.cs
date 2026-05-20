using UnityEngine;

public class WirePath : MonoBehaviour
{
    public Transform[] pathPoints; 
    
    private void OnDrawGizmos()
    {
        if (pathPoints == null || pathPoints.Length < 2) return;

        Gizmos.color = Color.orange;
        for (int i = 0; i < pathPoints.Length - 1; i++)
        {
            if (pathPoints[i] != null && pathPoints[i+1] != null)
            {
                Gizmos.DrawLine(pathPoints[i].position, pathPoints[i+1].position);
            }
        }
    }
}