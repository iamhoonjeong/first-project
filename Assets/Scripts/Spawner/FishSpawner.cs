using System.Collections;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [SerializeField] Transform fishParent;

    [Header("Spawner Settings")]
    private float fishSpawnerWidth;
    private float fishSpawnerHeight;

    [Header("Fish Settings")]
    [SerializeField] private GameObject fishPrefab;

    private void Start()
    {
        FindAndSetFishParent();
        SetSpawnerSize();
        StartCoroutine(SpawnFishRoutine());
    }

    private void SetSpawnerSize()
    {
        if (GameManager.instance.mainCamera == null) return;

        fishSpawnerHeight = GameManager.instance.screenHeight;
        fishSpawnerWidth = GameManager.instance.screenWidth / 3f;

        Vector3 currentScale = transform.localScale;
        transform.localScale = new Vector3(fishSpawnerWidth, fishSpawnerHeight, currentScale.z);
    }

    public void SpawnFish()
    {
        if (fishPrefab == null) return;

        Vector3 center = transform.position;
        float halfWidth = transform.localScale.x * 0.5f;
        float halfHeight = transform.localScale.y * 0.5f;

        float randomX = Random.Range(center.x - halfWidth, center.x + halfWidth);
        float randomY = Random.Range(center.y - halfHeight, center.y + halfHeight);

        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

        Instantiate(fishPrefab, spawnPosition, Quaternion.identity, fishParent);

        SpawnManager.instance.UpdateFishAmountText(++SpawnManager.instance.fishAmount); // temp
    }

    private IEnumerator SpawnFishRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(SpawnManager.instance.fishSpawnInterval);

            if (SpawnManager.instance.isFishSpawning)
                SpawnFish();
        }
    }

    private void FindAndSetFishParent()
    {
        if (fishParent == null || !fishParent.gameObject.scene.IsValid())
        {
            GameObject parentObj = GameObject.Find("Fishes");

            if (parentObj != null)
                fishParent = parentObj.transform;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(transform.localScale.x, transform.localScale.y, 0.1f));
    }
}
