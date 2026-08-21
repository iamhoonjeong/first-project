using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BaitSpawner : MonoBehaviour
{
    public static event Action<List<Transform>> OnBaitsSpawned;

    [SerializeField] private GameObject baitPrefab;
    [SerializeField] private Transform baitParentObject;

    [SerializeField] private List<Bait> baits = new List<Bait>();
    [SerializeField] private List<Transform> baitTransforms = new List<Transform>();

    private bool isSpawning = false;

    public void SpawnBait()
    {
        if (baitPrefab == null) return;

        if (isSpawning)
        {
            Debug.LogWarning("Calling SpawnBait() Somewhere");
            return;
        }

        DestroyAllBaits();
        StartCoroutine(SpawnAllBaitsCoroutine());
    }

    private IEnumerator SpawnAllBaitsCoroutine()
    {
        isSpawning = true;
        Debug.Log($"Bait spawn starts, the amount will be: {SpawnManager.instance.baitQuantity}");

        float leftPadding = GameManager.instance.mainCamera.ViewportToWorldPoint(new Vector3(SpawnManager.instance.baitPaddingPercent, 0f, 0f)).x;
        float rightPadding = GameManager.instance.mainCamera.ViewportToWorldPoint(new Vector3(1f - SpawnManager.instance.baitPaddingPercent, 0f, 0f)).x;
        float baitLineStartPosition = (GameManager.instance.screenHeight / 2) + (GameManager.instance.screenHeight / 6);

        int baitQuantity = SpawnManager.instance.baitQuantity;
        float spawnTotalSpaceWidth = rightPadding - leftPadding;
        float spawnSectionWidth = spawnTotalSpaceWidth / baitQuantity;

        List<int> sectionSuffleList = new List<int>();
        for (int i = 0; i < baitQuantity; i++) sectionSuffleList.Add(i);

        for (int i = 0; i < sectionSuffleList.Count; i++)
        {
            int randomNumber = Random.Range(i, sectionSuffleList.Count);
            int temp = sectionSuffleList[i];
            sectionSuffleList[i] = sectionSuffleList[randomNumber];
            sectionSuffleList[randomNumber] = temp;
        }

        for (int i = 0; i < baitQuantity; i++)
        {
            if (i > 0 && i % 50 == 0)
            {
                yield return null;
            }

            int sectionIndex = sectionSuffleList[i];
            float sectionStart = leftPadding + (sectionIndex * spawnSectionWidth);
            float sectionEnd = sectionStart + spawnSectionWidth;

            float padding = spawnSectionWidth * 0.1f;
            float targetXPosition = Random.Range(sectionStart + padding, sectionEnd - padding);

            Vector3 spawnPos = new Vector3(targetXPosition, baitLineStartPosition, 0f);
            GameObject baitObject = Instantiate(baitPrefab, spawnPos, Quaternion.identity, baitParentObject);

            Bait bait = baitObject.GetComponent<Bait>();
            bait.InitBaitPosition(targetXPosition, baitLineStartPosition);
            bait.name = $"Bait_{i + 1}";

            baits.Add(bait);
            baitTransforms.Add(bait.transform);
        }

        OnBaitsSpawned?.Invoke(baitTransforms);
        isSpawning = false;
        Debug.Log("Bait spawn completed");
    }

    public void DestroyAllBaits()
    {
        StopAllCoroutines();

        foreach (Bait bait in baits)
        {
            if (bait != null)
                Destroy(bait.gameObject);
        }

        if (baitParentObject != null)
        {
            foreach (Transform child in baitParentObject)
                Destroy(child.gameObject);
        }

        baits.Clear();
        baitTransforms.Clear();
    }
}