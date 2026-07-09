using System;
using System.Collections;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

public class Fish : MonoBehaviour, IDamageable
{
    [SerializeField] private Transform bait;
    [SerializeField] private float moveSpeed = 3f;
    private Vector2 startPosition;
    [SerializeField] GameObject fishPrefab;
    public int hp = 2;

    private void Start()
    {
        print(bait.position);
        startPosition = new Vector2(transform.position.x, transform.position.y);
    }

    private void FixedUpdate()
    {
        if (bait == null) return;

        transform.position = Vector3.MoveTowards(transform.position, bait.position, moveSpeed * Time.fixedDeltaTime);

        Vector3 direction = bait.position - transform.position;

        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }

    public void TakeDamage()
    {
        print($"hit remain:{hp}hp");
        hp--;

        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {

        StartCoroutine(RespawnCoroutine());
    }

    private IEnumerator RespawnCoroutine()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false; // FixedUpdate도 멈추게 스크립트 비활성화
        yield return new WaitForSeconds(1f);
        GameObject respawn = Instantiate(fishPrefab, startPosition, Quaternion.identity);

        Fish newFish = respawn.GetComponent<Fish>();
        if (newFish != null)
        {
            newFish.bait = this.bait;
            newFish.fishPrefab = this.fishPrefab;
        }
        Destroy(gameObject);
    }
}
