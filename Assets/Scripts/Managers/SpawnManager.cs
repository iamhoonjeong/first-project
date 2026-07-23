using System;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager instance { get; private set; }

    [Header("Bait Settings")]
    [SerializeField] public int baitQuantity = 2;
    [Range(0f, 0.5f)][SerializeField] public float baitPaddingPercent = 0.2f;
    [SerializeField] public float baitSpawnDelay = 0.5f;

    [Header("Fish Settings")]
    [SerializeField] public bool isFishSpawning = true;
    [SerializeField] public float fishSpawnInterval = 1f;

    [Header("Spawner")]
    [SerializeField] private Transform fishSpawnerParent;
    [SerializeField] private FishSpawner fishSpawner;
    [SerializeField] public BaitSpawner baitSpawner;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        SpawnTwoFishSpawners();
        baitSpawner.SpawnBait();
    }

    private void SpawnTwoFishSpawners()
    {
        Vector3 cameraPosition = GameManager.instance.mainCamera.transform.position;
        float[] directions = { -1f, 1f };
        float spawnerWidth = GameManager.instance.screenWidth / 3f;
        float screenHalfWidth = GameManager.instance.screenWidth / 2f;

        foreach (float direction in directions)
        {
            float targetXPosition = cameraPosition.x + (direction * (screenHalfWidth + spawnerWidth));
            Vector3 spawnPosition = new Vector3(targetXPosition, cameraPosition.y, transform.position.z);

            Instantiate(fishSpawner, spawnPosition, Quaternion.identity, fishSpawnerParent);
        }
    }
}
