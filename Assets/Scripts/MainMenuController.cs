using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

public class MainMenuController : MonoBehaviour
{
    [Header("Assets UXML")]
    [SerializeField] private VisualTreeAsset menuPrincipalUXML;
    [SerializeField] private VisualTreeAsset creditosUXML;
    [SerializeField] private VisualTreeAsset vacioUXML;
    [SerializeField] private VisualTreeAsset accesibilidadUXML;

    [Header("Configuración de Escenas")]
    [SerializeField] private string nombreEscenaJuego = "EscenaPrincipalJuego";

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoClick;

    private VisualElement root;

    // --- ACCESIBILIDAD ---
    private bool esAltoContraste = false;
    private float multiplicadorFuente = 1.2f;
    private const float TAMAÑO_BASE_FUENTE = 24f;

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        CargarMenuPrincipal();
    }

    // --- NAVEGACIÓN ---

    public void CargarMenuPrincipal()
    {
        VisualElement menu = menuPrincipalUXML.Instantiate();
        ConfigurarBasePanel(menu);

        // Conexión con el videojuego: botón Jugar
        menu.Q<Button>("btnJugar").clicked += IniciarJuego;

        // Otros botones
        menu.Q<Button>("btnContinuar").clicked += () => { PlayClickSound(); CargarVacio(); };
        menu.Q<Button>("btnOpciones").clicked += () => { PlayClickSound(); CargarVacio(); };
        menu.Q<Button>("btnCreditos").clicked += () => { PlayClickSound(); CargarCreditos(); };
        menu.Q<Button>("btnSalir").clicked += () => { PlayClickSound(); SalirJuego(); };

        FinalizarCarga(menu);
    }

    private void IniciarJuego()
    {
        PlayClickSound();
        Debug.Log("Cargando escena: " + nombreEscenaJuego);
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    private void CargarCreditos()
    {
        VisualElement panel = creditosUXML.Instantiate();
        ConfigurarBasePanel(panel);

        panel.Q<VisualElement>("btnCerrarCreditos")
            ?.RegisterCallback<ClickEvent>(_ => { PlayClickSound(); CargarMenuPrincipal(); });

        FinalizarCarga(panel);
    }

    private void CargarVacio()
    {
        VisualElement panel = vacioUXML.Instantiate();
        ConfigurarBasePanel(panel);

        panel.Q<Button>("btnVolver")
            ?.RegisterCallback<ClickEvent>(_ => { PlayClickSound(); CargarMenuPrincipal(); });

        FinalizarCarga(panel);
    }

    private void CargarAccesibilidad()
    {
        VisualElement panel = accesibilidadUXML.Instantiate();
        ConfigurarBasePanel(panel);

        panel.Q<Button>("btnContraste")
            ?.RegisterCallback<ClickEvent>(_ => { PlayClickSound(); AlternarContraste(); });

        panel.Q<Button>("btnSubirFuente")
            ?.RegisterCallback<ClickEvent>(_ => { PlayClickSound(); CambiarTamañoFuente(0.1f); });

        panel.Q<Button>("btnBajarFuente")
            ?.RegisterCallback<ClickEvent>(_ => { PlayClickSound(); CambiarTamañoFuente(-0.1f); });

        panel.Q<Button>("btnVolver")
            ?.RegisterCallback<ClickEvent>(_ => { PlayClickSound(); CargarMenuPrincipal(); });

        FinalizarCarga(panel);
    }

    // --- LÓGICA DE AUDIO ---
    private void PlayClickSound()
    {
        if (audioSource != null && sonidoClick != null)
        {
            audioSource.PlayOneShot(sonidoClick);
        }
    }

    // --- LÓGICA DE ACCESIBILIDAD ---

    private void AlternarContraste()
    {
        esAltoContraste = !esAltoContraste;
        AplicarAjustesGlobales();
    }

    private void CambiarTamañoFuente(float delta)
    {
        multiplicadorFuente = Mathf.Clamp(multiplicadorFuente + delta, 0.8f, 1.6f);
        AplicarAjustesGlobales();
    }

    private void AplicarAjustesGlobales()
    {
        if (esAltoContraste)
            root.AddToClassList("alto-contraste-root");
        else
            root.RemoveFromClassList("alto-contraste-root");

        float tamañoFinal = TAMAÑO_BASE_FUENTE * multiplicadorFuente;

        root.Query<Label>().ForEach(label => label.style.fontSize = tamañoFinal);
        root.Query<Button>().ForEach(button => button.style.fontSize = tamañoFinal);
    }

    // --- UTILIDADES ---

    private void ConfigurarBasePanel(VisualElement panel)
    {
        root.Clear();

        panel.style.flexGrow = 1;
        panel.style.width = Length.Percent(100);
        panel.style.height = Length.Percent(100);

        var btnAcc = panel.Q<VisualElement>("iconoAccesibilidad")
                  ?? panel.Q<VisualElement>(className: "icono-accesibilidad");

        btnAcc?.RegisterCallback<ClickEvent>(_ => { PlayClickSound(); CargarAccesibilidad(); });
    }

    private void FinalizarCarga(VisualElement panel)
    {
        root.Add(panel);
        AplicarAjustesGlobales();
    }

    private void SalirJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}