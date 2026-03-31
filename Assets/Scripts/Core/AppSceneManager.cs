using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ConejoPascua.Core
{
    /// <summary>
    /// Gestor principal de escenas de la aplicación.
    /// Implementa patrón Singleton thread-safe con transiciones de fade.
    /// </summary>
    public class AppSceneManager : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Singleton
        // ─────────────────────────────────────────────
        private static AppSceneManager _instance;
        private static readonly object _lock = new object();

        /// <summary>Instancia única del AppSceneManager.</summary>
        public static AppSceneManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        // Buscar instancia existente en la escena
                        _instance = FindObjectOfType<AppSceneManager>();

                        if (_instance == null)
                        {
                            // Crear GameObject automáticamente si no existe
                            GameObject singletonObject = new GameObject("AppSceneManager");
                            _instance = singletonObject.AddComponent<AppSceneManager>();
                            Debug.Log("[AppSceneManager] Instancia creada automáticamente.");
                        }
                    }
                    return _instance;
                }
            }
        }

        // ─────────────────────────────────────────────
        // Enumeración de escenas
        // ─────────────────────────────────────────────

        /// <summary>Escenas disponibles en la aplicación.</summary>
        public enum AppScene
        {
            Home      = 0,
            Calling   = 1,
            VideoCall = 2
        }

        // ─────────────────────────────────────────────
        // Nombres de escenas (deben coincidir con Build Settings)
        // ─────────────────────────────────────────────
        private const string SCENE_HOME       = "HomeScene";
        private const string SCENE_CALLING    = "CallingScene";
        private const string SCENE_VIDEO_CALL = "VideoCallScene";

        // ─────────────────────────────────────────────
        // Configuración de transición
        // ─────────────────────────────────────────────

        [Header("Configuración de Transición")]
        [Tooltip("Duración del fade en segundos.")]
        [SerializeField] private float fadeDuration = 0.4f;

        [Tooltip("Canvas usado para el efecto de fade (se crea automáticamente si es null).")]
        [SerializeField] private Canvas fadeCanvas;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Escena actualmente activa.</summary>
        private AppScene _currentScene = AppScene.Home;

        /// <summary>Indica si hay una transición en curso.</summary>
        private bool _isTransitioning = false;

        /// <summary>Imagen negra usada para el fade.</summary>
        private Image _fadeImage;

        // ─────────────────────────────────────────────
        // Eventos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Se dispara cuando la escena cambia.
        /// Parámetros: (AppScene escenaAnterior, AppScene escenaNueva)
        /// </summary>
        public static event Action<AppScene, AppScene> OnSceneChanged;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Garantizar instancia única
            if (_instance != null && _instance != this)
            {
                Debug.LogWarning("[AppSceneManager] Instancia duplicada detectada. Destruyendo.");
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // Inicializar overlay de fade
            InicializarFadeOverlay();

            Debug.Log("[AppSceneManager] Inicializado correctamente.");
        }

        private void OnDestroy()
        {
            // Limpiar referencia singleton al destruir
            if (_instance == this)
            {
                _instance = null;
            }
        }

        // ─────────────────────────────────────────────
        // Métodos públicos de navegación
        // ─────────────────────────────────────────────

        /// <summary>Navega a la escena principal (Home).</summary>
        public void GoToHome()
        {
            GoToScene(AppScene.Home);
        }

        /// <summary>Navega a la escena de marcación (Calling).</summary>
        public void GoToCalling()
        {
            GoToScene(AppScene.Calling);
        }

        /// <summary>Navega a la escena de videollamada (VideoCall).</summary>
        public void GoToVideoCall()
        {
            GoToScene(AppScene.VideoCall);
        }

        /// <summary>
        /// Navega a la escena especificada con transición de fade.
        /// Ignora la llamada si ya hay una transición en curso.
        /// </summary>
        /// <param name="escenaDestino">La escena de destino.</param>
        public void GoToScene(AppScene escenaDestino)
        {
            if (_isTransitioning)
            {
                Debug.LogWarning("[AppSceneManager] Ya hay una transición en curso. Solicitud ignorada.");
                return;
            }

            if (escenaDestino == _currentScene)
            {
                Debug.LogWarning($"[AppSceneManager] Ya estás en la escena {escenaDestino}. Solicitud ignorada.");
                return;
            }

            StartCoroutine(TransicionarEscena(escenaDestino));
        }

        /// <summary>Devuelve la escena actualmente activa.</summary>
        public AppScene GetCurrentScene()
        {
            return _currentScene;
        }

        /// <summary>Devuelve true si hay una transición en progreso.</summary>
        public bool IsTransitioning()
        {
            return _isTransitioning;
        }

        // ─────────────────────────────────────────────
        // Coroutine principal de transición
        // ─────────────────────────────────────────────

        /// <summary>
        /// Coroutine que gestiona la transición completa:
        /// Fade Out → Cargar escena async → Fade In → Notificar evento.
        /// </summary>
        private IEnumerator TransicionarEscena(AppScene escenaDestino)
        {
            _isTransitioning = true;
            AppScene escenaAnterior = _currentScene;

            Debug.Log($"[AppSceneManager] Iniciando transición: {escenaAnterior} → {escenaDestino}");

            // 1. Fade OUT (pantalla se pone negra)
            yield return StartCoroutine(FadeHaciaColor(Color.black));

            // 2. Cargar la nueva escena de forma asíncrona
            string nombreEscena = ObtenerNombreEscena(escenaDestino);
            AsyncOperation operacionCarga = SceneManager.LoadSceneAsync(nombreEscena);

            if (operacionCarga == null)
            {
                Debug.LogError($"[AppSceneManager] No se pudo cargar la escena: {nombreEscena}. ¿Está incluida en Build Settings?");
                // Fade IN de vuelta para no dejar pantalla negra
                yield return StartCoroutine(FadeHaciaColor(Color.clear));
                _isTransitioning = false;
                yield break;
            }

            // No activar automáticamente hasta que esté lista
            operacionCarga.allowSceneActivation = false;

            // Esperar hasta que la carga esté casi completada (0.9 = lista para activar)
            while (operacionCarga.progress < 0.9f)
            {
                yield return null;
            }

            // Activar la escena cargada
            operacionCarga.allowSceneActivation = true;

            // Esperar un frame para que la escena termine de inicializarse
            yield return null;
            yield return null;

            // 3. Actualizar estado interno
            _currentScene = escenaDestino;

            // 4. Fade IN (pantalla vuelve a ser visible)
            yield return StartCoroutine(FadeHaciaColor(Color.clear));

            _isTransitioning = false;

            // 5. Disparar evento de cambio de escena
            OnSceneChanged?.Invoke(escenaAnterior, escenaDestino);

            Debug.Log($"[AppSceneManager] Transición completada: {escenaAnterior} → {escenaDestino}");
        }

        // ─────────────────────────────────────────────
        // Coroutines de Fade
        // ─────────────────────────────────────────────

        /// <summary>
        /// Realiza un fade gradual desde el color actual hasta el color objetivo.
        /// </summary>
        private IEnumerator FadeHaciaColor(Color colorObjetivo)
        {
            if (_fadeImage == null)
            {
                Debug.LogWarning("[AppSceneManager] No hay imagen de fade. Saltando animación.");
                yield break;
            }

            Color colorInicial = _fadeImage.color;
            float tiempoTranscurrido = 0f;

            while (tiempoTranscurrido < fadeDuration)
            {
                tiempoTranscurrido += Time.deltaTime;
                float progreso = Mathf.Clamp01(tiempoTranscurrido / fadeDuration);
                _fadeImage.color = Color.Lerp(colorInicial, colorObjetivo, progreso);
                yield return null;
            }

            // Asegurar el color final exacto
            _fadeImage.color = colorObjetivo;
        }

        // ─────────────────────────────────────────────
        // Utilidades privadas
        // ─────────────────────────────────────────────

        /// <summary>
        /// Retorna el nombre de escena correspondiente al enum AppScene.
        /// </summary>
        private string ObtenerNombreEscena(AppScene escena)
        {
            switch (escena)
            {
                case AppScene.Home:      return SCENE_HOME;
                case AppScene.Calling:   return SCENE_CALLING;
                case AppScene.VideoCall: return SCENE_VIDEO_CALL;
                default:
                    Debug.LogError($"[AppSceneManager] Escena desconocida: {escena}");
                    return SCENE_HOME;
            }
        }

        /// <summary>
        /// Crea el Canvas y la Image de fade de forma programática.
        /// Se usa cuando no se asigna uno en el Inspector.
        /// </summary>
        private void InicializarFadeOverlay()
        {
            // Si ya existe un Canvas asignado, buscar la imagen en él
            if (fadeCanvas != null)
            {
                _fadeImage = fadeCanvas.GetComponentInChildren<Image>();
                if (_fadeImage != null)
                {
                    _fadeImage.color = Color.clear;
                    return;
                }
            }

            // Crear Canvas de fade programáticamente
            GameObject canvasGO = new GameObject("FadeCanvas");
            canvasGO.transform.SetParent(transform);

            fadeCanvas = canvasGO.AddComponent<Canvas>();
            fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Asegurar que el fade se dibuje encima de todo
            fadeCanvas.sortingOrder = 999;

            // Agregar CanvasScaler para independencia de resolución
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1024, 768);

            canvasGO.AddComponent<GraphicRaycaster>();

            // Crear imagen negra que cubre toda la pantalla
            GameObject imagenGO = new GameObject("FadeImage");
            imagenGO.transform.SetParent(canvasGO.transform, false);

            _fadeImage = imagenGO.AddComponent<Image>();
            _fadeImage.color = Color.clear;

            // Extender la imagen a toda la pantalla
            RectTransform rt = _fadeImage.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Debug.Log("[AppSceneManager] Overlay de fade creado automáticamente.");
        }
    }
}
