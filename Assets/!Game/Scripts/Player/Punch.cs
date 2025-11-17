using UnityEngine;

public class Punch : MonoBehaviour
{
    public Transform owner; // сюди ми зберігаємо, хто створив цей удар
    public float radius = 1.5f;
    public float speed = 360f;

    private float angle = 0f;

    void Update()
    {
        if (owner == null) return;

        // рух по колу навколо гравця
        angle += speed * Time.deltaTime;
        Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
        transform.position = owner.position + offset;

        // через певний час можна знищити
        if (angle > 180f) // півкола достатньо для "удару"
        {
            Destroy(gameObject);
        }
    }
}
