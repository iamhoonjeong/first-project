using System;
using System.Collections;
using TMPro;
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
    [SerializeField] public float fishSpawnInterval;
    public bool isBaitSpawning;
    public float baitSpawnedFinishTime = 0;
    [SerializeField] public float baitSpawnedFinishDelay;

    [Header("Spawner")]
    [SerializeField] private Transform fishSpawnerParent;
    [SerializeField] private GameObject fishSpawnerPrefab;
    [SerializeField] private BaitSpawner baitSpawner;
    [SerializeField] private Transform deadzoneParent;
    [SerializeField] private GameObject deadzonePrefab;

    [Header("UI Infomation")]
    [SerializeField] private TextMeshProUGUI fishAmountText;
    public int fishAmount = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        Invoke(nameof(SpawnBait), 3f);
        Invoke(nameof(DestroyAllBaits), 6f);
        Invoke(nameof(SpawnBait), 9f);

        SpawnTwoFishSpawners();
        SpawnTwoDeadzones();
    }

    private void SpawnTwoFishSpawners()
    {
        Vector3 cameraPosition = GameManager.instance.mainCamera.transform.position;
        int[] directions = { -1, 1 };
        float spawnerWidth = GameManager.instance.screenWidth / 3f;
        float screenHalfWidth = GameManager.instance.screenWidth / 2f;

        foreach (int direction in directions)
        {
            float targetXPosition = cameraPosition.x + (direction * (screenHalfWidth + spawnerWidth));
            Vector3 spawnPosition = new Vector3(targetXPosition, cameraPosition.y, transform.position.z);

            Instantiate(fishSpawnerPrefab, spawnPosition, Quaternion.identity, fishSpawnerParent);
        }
    }

    private void SpawnTwoDeadzones()
    {
        Vector3 cameraPosition = GameManager.instance.mainCamera.transform.position;
        int[] directions = { -1, 1 };
        float spawnerWidth = GameManager.instance.screenWidth / 3f;
        float screenWidth = GameManager.instance.screenWidth;

        foreach (int direction in directions)
        {
            float targetXPosition = cameraPosition.x + (direction * (screenWidth + spawnerWidth));
            Vector3 spawnPosition = new Vector3(targetXPosition, cameraPosition.y, transform.position.z);

            Instantiate(deadzonePrefab, spawnPosition, Quaternion.identity, deadzoneParent);
        }
    }

    [ContextMenu("Spawn Bait(s) based on baitQuantity")]
    public void SpawnBait()
    {
        baitSpawner.SpawnBait();
        StartCoroutine(SetBaitSpawnedTimeForFish(true, 0));
        StartCoroutine(SetBaitSpawnedTimeForFish(false, baitSpawnedFinishDelay));

    }

    private IEnumerator SetBaitSpawnedTimeForFish(bool boolean, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (boolean)
            baitSpawnedFinishTime = Time.time + baitSpawnedFinishDelay;

        isBaitSpawning = boolean;
    }

    [ContextMenu("Destroy All Baits")]
    public void DestroyAllBaits()
    {
        baitSpawner.DestroyAllBaits();
    }

    [ContextMenu("Destroy All Fishes")]
    public void DestroyAllFishes()
    {
        Fish[] fishes = FindObjectsByType<Fish>();

        foreach (Fish fish in fishes)
            Destroy(fish.gameObject);

        fishAmount = 0;
        UpdateFishAmountText(fishAmount);

    }

    public void UpdateFishAmountText(int fishAmount)
    {
        fishAmountText.text = $"Fishes: {fishAmount}";
    }
}
