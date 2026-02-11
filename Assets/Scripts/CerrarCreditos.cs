using UnityEngine;
using UnityEngine.UIElements;

public class CerrarCreditos : MonoBehaviour
{
    private void OnEnable()
    {
        // Obtiene la UI (UIDocument del objeto)
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Busca el botón por su nombre en el UXML
        var btnCerrar = root.Q<VisualElement>("btnCerrarCreditos");

        if (btnCerrar != null)
        {
            btnCerrar.RegisterCallback<ClickEvent>(ev => CerrarJuego());
        }
        else
        {
            Debug.LogError("No se encontró el botón 'btnCerrarCreditos' en el UXML.");
        }
    }

    private void CerrarJuego()
    {
        Debug.Log("Cerrando aplicación...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Detener play en editor
#else
        Application.Quit(); // Cerrar juego en build
#endif
    }
}
