using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private RespawnManager respawnManager => RespawnManager.instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
