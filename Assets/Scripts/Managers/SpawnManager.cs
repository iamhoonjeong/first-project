using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager instance { get; private set; }
    public static event Action<Transform, Transform> OnBaitsSpawned;

    private Camera mainCamera;

    [Header("Bait Settings")]
    [SerializeField] private Bait baitPrefab;
    [Range(0f, 0.5f)][SerializeField] private float screenPaddingPercent = 0.15f;
    [SerializeField] private float minimumDistance = 3f;

    private Transform firstBaitTransform;
    private Transform secondBaitTransform;

    [Header("Fish Settings")]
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

    private void Start()
    {
        mainCamera = Camera.main;
        SpawnTwoBaits();
    }

    public void OnFishDied(Vector2 position) => StartCoroutine(RespawnCoroutine(position));

    private IEnumerator RespawnCoroutine(Vector2 position)
    {
        yield return new WaitForSeconds(spawnDelay);

        SpawnFish(position);
    }

    private void SpawnTwoBaits()
    {
        if (baitPrefab == null || mainCamera == null) return;

        float originalYPosition = baitPrefab.transform.position.y;

        float leftPadding = mainCamera.ViewportToWorldPoint(new Vector3(screenPaddingPercent, 0f, 0f)).x;
        float rightPadding = mainCamera.ViewportToWorldPoint(new Vector3(1f - screenPaddingPercent, 0f, 0f)).x;

        float firstBaitXPosition = Random.Range(leftPadding, rightPadding);
        float SecondBaitXPosition;

        float forbiddenLeft = firstBaitXPosition - minimumDistance;
        float forbiddenRight = firstBaitXPosition + minimumDistance;

        bool hasLeftSpace = forbiddenLeft > leftPadding;
        bool hasRightSpace = forbiddenRight < rightPadding;

        if (hasLeftSpace && hasRightSpace)
        {
            if (Random.value < 0.5f)
                SecondBaitXPosition = Random.Range(leftPadding, forbiddenLeft);
            else
                SecondBaitXPosition = Random.Range(forbiddenRight, rightPadding);
        }
        else if (hasLeftSpace)
        {
            SecondBaitXPosition = Random.Range(leftPadding, forbiddenLeft);
        }
        else if (hasRightSpace)
        {
            SecondBaitXPosition = Random.Range(forbiddenRight, rightPadding);
        }
        else
        {
            float screenCenter = (leftPadding + rightPadding) / 2f;
            SecondBaitXPosition = (firstBaitXPosition < screenCenter) ? rightPadding : leftPadding;
        }

        StartCoroutine(BaitSpawnCoroutine(1f, firstBaitXPosition, originalYPosition, "Bait_First", (spawnedBait) => firstBaitTransform = spawnedBait.transform));

        StartCoroutine(BaitSpawnCoroutine(1.5f, SecondBaitXPosition, originalYPosition, "Bait_Second", (spawnedBait) =>
        {
            secondBaitTransform = spawnedBait.transform;
            CheckAndInvokeEvent();
        }));
    }

    private IEnumerator BaitSpawnCoroutine(float delay, float xPosition, float yPosition, string name = "", System.Action<Bait> onComplete = null)
    {
        yield return new WaitForSeconds(delay);

        Bait bait = Instantiate(baitPrefab);
        bait.InitBaitPosition(xPosition, yPosition);
        bait.name = name;

        onComplete?.Invoke(bait);
    }

    private void CheckAndInvokeEvent()
    {
        if (firstBaitTransform != null && secondBaitTransform != null)
            OnBaitsSpawned?.Invoke(firstBaitTransform, secondBaitTransform);
    }

    private void SpawnFish(Vector2 position)
    {
        GameObject newFish = Instantiate(basicFishPrefab, position, Quaternion.identity);
    }
}
