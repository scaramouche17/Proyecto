using UnityEngine;
using TMPro; // Asegúrate de usar TextMeshPro si tus textos son de ese tipo
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int lives = 3;
    public int points = 0;
    public int pointsToWin = 5;

    public TextMeshProUGUI textVidas;   // Arrastra TextVidas aquí
    public TextMeshProUGUI textPuntos;  // Arrastra TextPuntos aquí
    public GameObject panelDerrota;     // Arrastra el Panel de Derrota aquí
    public GameObject objetoSalida;     // Arrastra el objeto de salida aquí

    void Start()
    {
        objetoSalida.SetActive(false); // Invisible al inicio
        panelDerrota.SetActive(false); // Oculto al inicio
        UpdateUI();
    }

    public void AddPoint()
    {
        points++;
        UpdateUI();
        if (points >= pointsToWin)
        {
            objetoSalida.SetActive(true); // Se hace visible al llegar a 5
        }
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();
        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        textVidas.text = "VIDAS: " + lives;
        textPuntos.text = "Puntos: " + points;
    }

    void GameOver()
    {
        panelDerrota.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego
        Debug.Log("Game Over");
    }
}