using UnityEngine;

public partial class Collectible : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Busca al GameManager en la escena y suma un punto
            FindObjectOfType<GameManager>().AddPoint();
            Destroy(gameObject);
        }
    }
}