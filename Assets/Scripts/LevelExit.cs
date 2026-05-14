using UnityEngine;
using UnityEngine.SceneManagement; // Imprescindible para cambiar de escena

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "SegundaEscena";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Esto nos dirá en la Consola si el Player está tocando la puerta
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Puerta tocada por el Player. Intentando cargar: " + nextSceneName);

            // Verificamos si la escena existe en el Build Settings antes de cargar
            SceneManager.LoadScene(nextSceneName);
        }
    }
}