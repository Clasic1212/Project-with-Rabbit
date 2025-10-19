using UnityEngine;

public class EnemyFollow2D : MonoBehaviour
{
    public float moveSpeed = 3f;          // швидкість руху
    public float detectionRadius = 8f;    // радіус, у якому ворог бачить гравця
    private Transform player;

    void Start()
    {
        // знаходимо гравця по тегу
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return; // якщо гравця немає

        // перевіряємо відстань до гравця
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < detectionRadius)
        {
            // рухаємось у напрямку гравця
            Vector2 direction = (player.position - transform.position).normalized;
            transform.position += (Vector3)direction * moveSpeed * Time.deltaTime;
        }
    }

    // просто щоб бачити радіус у Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}