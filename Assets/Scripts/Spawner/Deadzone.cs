using UnityEngine;

public class Deadzone : MonoBehaviour
{
    [Header("Spawner Settings")]
    private float deadzoneWidth;
    private float deadzoneHeight;

    private void Start()
    {
        SetDeadzoneSize();
    }

    private void SetDeadzoneSize()
    {
        if (GameManager.instance.mainCamera == null) return;

        deadzoneHeight = GameManager.instance.screenHeight * 1.5f;
        deadzoneWidth = GameManager.instance.screenWidth / 3f;

        Vector3 currentScale = transform.localScale;
        transform.localScale = new Vector3(deadzoneWidth, deadzoneHeight, currentScale.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Fish fish = collision.GetComponent<Fish>();

        if (fish != null)
            Destroy(fish.gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(transform.localScale.x, transform.localScale.y, 0.1f));
    }
}
