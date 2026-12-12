using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool playerCanMove = true;
    private GameObject player;
    private PlayerControler playerControler;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerControler = player.GetComponent<PlayerControler>();
    }

    private void Update()
    {
        playerControler.canMove = playerCanMove;
    }
}
