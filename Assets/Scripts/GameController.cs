using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance; 

    public bool plrHaveKey = false;
    private PlayerController player;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = Object.FindFirstObjectByType<PlayerController>();
    }

    void Update()
    {
        if (player != null)
        {
            if (player.life <= 0)
            {
                Destroy(player.gameObject);
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
            }
        }
    }
}