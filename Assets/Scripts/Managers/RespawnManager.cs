using System.Collections;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager instance { get; private set; }

    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private Transform bait;
    [SerializeField] private float spawnDelay = 1f;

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

    public void OnFishDied(Vector2 position)
    {
        StartCoroutine(SpawnCoroutine(position));
    }

    private IEnumerator SpawnCoroutine(Vector2 position)
    {
        yield return new WaitForSeconds(spawnDelay);

        SpawnFish(position);
    }

    private void SpawnFish(Vector2 position)
    {
        GameObject newFish = Instantiate(fishPrefab, position, Quaternion.identity);
        Fish fish = newFish.GetComponent<Fish>();
        fish.bait = this.bait.transform;
    }
}
