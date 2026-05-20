using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance; 

    public bool plrHaveKey;
    private PlayerController _player;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        _player = Object.FindAnyObjectByType<PlayerController>();
    }

    void Update()
    {
        if (_player != null)
        {
            if (_player.life <= 0)
            {
                Destroy(_player.gameObject);
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
            }
        }
    }
}