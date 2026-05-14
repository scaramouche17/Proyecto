using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;
    public float leftLimit = -5f;
    public float rightLimit = 5f;

    private int direction = 1;

    void Update()
    {
        // Movimiento horizontal
        transform.Translate(Vector2.right * speed * direction * Time.deltaTime);

        // Cambiar dirección al llegar a los límites
        if (transform.position.x >= rightLimit)
        {
            direction = -1;
            Flip();
        }
        else if (transform.position.x <= leftLimit)
        {
            direction = 1;
            Flip();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FindObjectOfType<GameManager>().LoseLife();

            // Opcional: Empujar al jugador o darle un tiempo de invulnerabilidad
            Debug.Log("El jugador ha sido golpeado!");
        }
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
