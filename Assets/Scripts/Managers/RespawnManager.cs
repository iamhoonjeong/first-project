using System.Collections;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager instance { get; private set; }

    [SerializeField] private GameObject basicFishPrefab;
    [SerializeField] private Transform baitPosition;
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

    public void OnFishDied(Vector2 position) => StartCoroutine(RespawnCoroutine(position));

    private IEnumerator RespawnCoroutine(Vector2 position)
    {
        yield return new WaitForSeconds(spawnDelay);

        SpawnFish(position);
    }

    private void SpawnFish(Vector2 position)
    {
        GameObject newFish = Instantiate(basicFishPrefab, position, Quaternion.identity);
        Fish fish = newFish.GetComponent<Fish>();
        fish.bait = baitPosition.transform;
    }
}
