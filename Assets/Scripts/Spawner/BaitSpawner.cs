using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class BaitSpawner : MonoBehaviour
{
    public static event Action<List<Transform>> OnBaitsSpawned;

    [SerializeField] private GameObject baitPrefab;
    [SerializeField] Transform baitParentObject;

    [SerializeField] private List<Bait> baits = new List<Bait>();
    [SerializeField] private List<Transform> baitTransforms = new List<Transform>();

    private float baitPaddingChecker = 3f;

    public void SpawnBait()
    {
        if (baitPrefab == null) return;

        float leftPadding = GameManager.instance.mainCamera.ViewportToWorldPoint(new Vector3(SpawnManager.instance.baitPaddingPercent, 0f, 0f)).x;
        float rightPadding = GameManager.instance.mainCamera.ViewportToWorldPoint(new Vector3(1f - SpawnManager.instance.baitPaddingPercent, 0f, 0f)).x;

        float baitLineStartPosition = (GameManager.instance.screenHeight / 2) + (GameManager.instance.screenHeight / 6);
        float baitXPositionFirst = Random.Range(leftPadding, rightPadding);
        float baitXPositionAfterFirstOne = 0f;

        float leftSpace = baitXPositionFirst - baitPaddingChecker;
        float rightSpace = baitXPositionFirst + baitPaddingChecker;

        bool hasLeftSpace = leftSpace > leftPadding;
        bool hasRightSpace = rightSpace < rightPadding;

        for (int i = 0; i < SpawnManager.instance.baitQuantity; i++)
        {
            if (i == 0)
                StartCoroutine(SpawnBaitCoroutine(SpawnManager.instance.baitSpawnDelay, baitXPositionFirst, baitLineStartPosition, $"Bait_{i + 1}", (spawnedBait) =>
                {
                    baitTransforms.Add(spawnedBait.transform);
                    OnSpawnBaitCompleted();
                }));
            else
            {
                int spaceSelect = Random.Range(0, 3); // 0: Left, 1: Right, 2: Center

                if (spaceSelect == 2)
                {
                    float constrainedLeft = Mathf.Clamp(leftSpace, leftPadding, rightPadding);
                    float constrainedRight = Mathf.Clamp(rightSpace, leftPadding, rightPadding);
                    float offset = baitPaddingChecker * 0.3f;

                    if ((constrainedRight - constrainedLeft) > (offset * 2f))
                    {
                        baitXPositionAfterFirstOne = Random.Range(constrainedLeft + offset, constrainedRight - offset);
                    }
                    else
                    {
                        spaceSelect = (hasLeftSpace && hasRightSpace) ? Random.Range(0, 2) : (hasLeftSpace ? 0 : 1);
                    }
                }

                if (spaceSelect != 2)
                {
                    if (hasLeftSpace && hasRightSpace)
                    {
                        if (spaceSelect == 0)
                            baitXPositionAfterFirstOne = Random.Range(leftPadding, leftSpace);
                        else
                            baitXPositionAfterFirstOne = Random.Range(rightSpace, rightPadding);
                    }
                    else if (hasLeftSpace)
                    {
                        baitXPositionAfterFirstOne = Random.Range(leftPadding, leftSpace);
                    }
                    else if (hasRightSpace)
                    {
                        baitXPositionAfterFirstOne = Random.Range(rightSpace, rightPadding);
                    }
                    else
                    {
                        baitXPositionAfterFirstOne = (baitXPositionFirst < GameManager.instance.screenCenter) ? rightPadding : leftPadding;
                    }
                }

                leftSpace = baitXPositionAfterFirstOne - baitPaddingChecker;
                rightSpace = baitXPositionAfterFirstOne + baitPaddingChecker;

                hasLeftSpace = leftSpace > leftPadding;
                hasRightSpace = rightSpace < rightPadding;

                StartCoroutine(SpawnBaitCoroutine(SpawnManager.instance.baitSpawnDelay, baitXPositionAfterFirstOne, baitLineStartPosition, $"Bait_{i + 1}", (spawnedBait) =>
                {
                    baitTransforms.Add(spawnedBait.transform);
                    OnSpawnBaitCompleted();
                }));
            }
        }
    }

    private IEnumerator SpawnBaitCoroutine(float delay, float xPosition, float yPosition, string name, Action<Bait> onComplete)
    {
        yield return new WaitForSeconds(delay);

        GameObject baitObject = Instantiate(baitPrefab, baitParentObject);
        Bait bait = baitObject.GetComponent<Bait>();
        bait.InitBaitPosition(xPosition, yPosition);
        bait.name = name;

        baits.Add(bait);
        onComplete?.Invoke(bait);
    }

    private void OnSpawnBaitCompleted()
    {
        if (baitTransforms.Count == SpawnManager.instance.baitQuantity)
            OnBaitsSpawned?.Invoke(baitTransforms);
    }

    public void DestroyAllBaits()
    {
        foreach (Bait bait in baits.ToList())
        {
            baits.Remove(bait);
            bait.DestroyBait();
        }

        foreach (Transform transform in baitTransforms.ToList())
        {
            baitTransforms.Remove(transform);
        }
    }
}
