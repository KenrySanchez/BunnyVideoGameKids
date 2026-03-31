using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ConejoPascua.Core;
using ConejoPascua.Bunny;

namespace ConejoPascua.UI
{
    /// <summary>
    /// VideoCallUIController - Controlador de la interfaz de la escena de videollamada.
    /// Gestiona el timer de llamada, el botón de colgar y la animación de hablar del conejo.
    /// Se comunica con GameManager para notificar el fin de la llamada.
    /// </summary>
    public class VideoCallUIController : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Referencias UI
        // ─────────────────────────────────────────────

        [Header("Elementos de la Interfaz")]
        [Tooltip("Botón para colgar la videollamada y volver a HomeScene.")]
        [SerializeField] private Button hangUpButton;

        [Tooltip("Texto que muestra el tiempo transcurrido de la videollamada (formato MM:SS).")]
        [SerializeField] private TextMeshProUGUI callTimerText;

        [Tooltip("Texto con el nombre del conejo que aparece durante la llamada.")]
        [SerializeField] private TextMeshProUGUI bunnyNameText;

        [Tooltip("Texto de estado de la llamada (ej: 'Videollamada activa').")]
        [SerializeField] private TextMeshProUGUI callStatusText;

        [Tooltip("Imagen de fondo de la escena de videollamada.")]
        [SerializeField] private Image backgroundImage;

        [Tooltip("Panel que contiene los controles de la llamada.")]
        [SerializeField] private GameObject callControlsPanel;

        // ─────────────────────────────────────────────
        // Referencias al conejo
        // ─────────────────────────────────────────────

        [Header("Conejo")]
        [Tooltip("Controlador principal del conejo para disparar animaciones.")]
        [SerializeField] private BunnyController bunnyController;

        // ─────────────────────────────────────────────
        // Configuración
        // ─────────────────────────────────────────────

        [Header("Configuración")]
        [Tooltip("Nombre del conejo que se muestra en la UI. " +
                 "Se sobreescribe si BunnyConfig tiene un nombre definido.")]
        [SerializeField] private string bunnyDisplayName = "Conejito Pascua";

        [Tooltip("Intervalo en segundos entre frases del conejo durante la llamada.")]
        [Range(3f, 15f)]
        [SerializeField] private float bunnySpeakInterval = 6f;

        [Tooltip("Si es true, el conejo habla periódicamente de forma automática.")]
        [SerializeField] private bool autoSpeak = true;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Tiempo transcurrido en segundos desde que inició la videollamada.</summary>
        private float _tiempoLlamada = 0f;

        /// <summary>Indica si el timer está activo y contando.</summary>
        private bool _timerActivo = false;

        /// <summary>Coroutine del timer de llamada.</summary>
        private Coroutine _coroutineTimer;

        /// <summary>Coroutine del habla automática del conejo.</summary>
        private Coroutine _coroutineAutoSpeak;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Intentar buscar referencias automáticamente si no fueron asignadas
            if (bunnyController == null)
                bunnyController = FindObjectOfType<BunnyController>();

            ValidarReferenciasUI();
        }

        private void Start()
        {
            // Configurar el botón de colgar
            ConfigurarBotonColgar();

            // Configurar textos iniciales
            ConfigurarUI();

            // Notificar al GameManager que la llamada comenzó
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartCall();
            }
            else
            {
                Debug.LogWarning("[VideoCallUIController] GameManager no encontrado. " +
                                 "La llamada se inicia sin notificar al manager.");
            }

            // Activar la animación inicial del conejo
            bunnyController?.PlayGreeting();

            // Iniciar el timer de la videollamada
            IniciarTimer();

            // Iniciar el habla automática del conejo si está habilitada
            if (autoSpeak)
            {
                _coroutineAutoSpeak = StartCoroutine(LoopHablaAutomatica());
            }

            Debug.Log("[VideoCallUIController] Escena de videollamada iniciada.");
        }

        private void OnDestroy()
        {
            // Desuscribir y limpiar
            if (hangUpButton != null)
                hangUpButton.onClick.RemoveAllListeners();

            DetenerCoroutines();
        }

        // ─────────────────────────────────────────────
        // Configuración de UI
        // ─────────────────────────────────────────────

        /// <summary>
        /// Configura el botón de colgar con su listener correspondiente.
        /// </summary>
        private void ConfigurarBotonColgar()
        {
            if (hangUpButton == null)
            {
                Debug.LogError("[VideoCallUIController] El botón de colgar no está asignado. " +
                               "El usuario no podrá terminar la llamada.");
                return;
            }

            hangUpButton.onClick.RemoveAllListeners();
            hangUpButton.onClick.AddListener(OnBotonColgarPresionado);

            Debug.Log("[VideoCallUIController] Botón de colgar configurado.");
        }

        /// <summary>
        /// Inicializa los textos y paneles de la UI al comenzar la escena.
        /// </summary>
        private void ConfigurarUI()
        {
            // Mostrar nombre del conejo
            if (bunnyNameText != null)
                bunnyNameText.text = bunnyDisplayName;

            // Mostrar estado inicial de la llamada
            if (callStatusText != null)
                callStatusText.text = "Videollamada activa";

            // Timer en 00:00
            ActualizarTextoTimer(0f);

            // Asegurarse de que el panel de controles sea visible
            if (callControlsPanel != null)
                callControlsPanel.SetActive(true);
        }

        // ─────────────────────────────────────────────
        // Timer de videollamada
        // ─────────────────────────────────────────────

        /// <summary>
        /// Inicia el contador de tiempo de la videollamada desde 00:00.
        /// </summary>
        private void IniciarTimer()
        {
            _tiempoLlamada = 0f;
            _timerActivo = true;

            if (_coroutineTimer != null)
                StopCoroutine(_coroutineTimer);

            _coroutineTimer = StartCoroutine(ContadorTimer());

            Debug.Log("[VideoCallUIController] Timer de videollamada iniciado.");
        }

        /// <summary>
        /// Detiene el contador de tiempo de la videollamada.
        /// </summary>
        private void DetenerTimer()
        {
            _timerActivo = false;

            if (_coroutineTimer != null)
            {
                StopCoroutine(_coroutineTimer);
                _coroutineTimer = null;
            }

            Debug.Log($"[VideoCallUIController] Timer detenido. Duración total: {FormatearTiempo(_tiempoLlamada)}");
        }

        /// <summary>
        /// Coroutine que incrementa el timer cada segundo y actualiza el texto de UI.
        /// </summary>
        private IEnumerator ContadorTimer()
        {
            while (_timerActivo)
            {
                // Esperar un frame completo para mayor precisión
                yield return new WaitForSeconds(1f);

                _tiempoLlamada += 1f;
                ActualizarTextoTimer(_tiempoLlamada);
            }
        }

        /// <summary>
        /// Actualiza el TextMeshPro del timer con el tiempo formateado.
        /// </summary>
        /// <param name="segundosTotales">Segundos transcurridos desde el inicio de la llamada.</param>
        private void ActualizarTextoTimer(float segundosTotales)
        {
            if (callTimerText == null) return;

            callTimerText.text = FormatearTiempo(segundosTotales);
        }

        /// <summary>
        /// Convierte un valor en segundos a formato legible MM:SS.
        /// </summary>
        /// <param name="segundosTotales">Total de segundos a formatear.</param>
        /// <returns>String con formato "MM:SS".</returns>
        private string FormatearTiempo(float segundosTotales)
        {
            int segundos = Mathf.FloorToInt(segundosTotales);
            int minutos = segundos / 60;
            int segs = segundos % 60;
            return $"{minutos:00}:{segs:00}";
        }

        // ─────────────────────────────────────────────
        // Habla automática del conejo
        // ─────────────────────────────────────────────

        /// <summary>
        /// Coroutine que hace que el conejo hable periódicamente durante la llamada.
        /// Simula que el conejo está interactuando con el niño.
        /// </summary>
        private IEnumerator LoopHablaAutomatica()
        {
            // Espera inicial antes de que el conejo empiece a hablar
            // (para dar tiempo al saludo de terminar)
            yield return new WaitForSeconds(bunnySpeakInterval);

            while (_timerActivo)
            {
                // El conejo comienza a hablar
                OnBunnySpeak();

                // Esperar el intervalo configurado antes de volver a hablar
                yield return new WaitForSeconds(bunnySpeakInterval);

                // El conejo deja de hablar y vuelve a Idle brevemente
                bunnyController?.StopTalking();

                // Pausa entre frases
                yield return new WaitForSeconds(1.5f);
            }
        }

        // ─────────────────────────────────────────────
        // Métodos públicos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Activa la animación de hablar del conejo.
        /// Puede llamarse externamente para sincronizar con eventos de audio
        /// o triggers de interacción del usuario.
        /// </summary>
        public void OnBunnySpeak()
        {
            if (bunnyController == null)
            {
                Debug.LogWarning("[VideoCallUIController] OnBunnySpeak: BunnyController no disponible.");
                return;
            }

            bunnyController.StartTalking();
            Debug.Log("[VideoCallUIController] El conejo está hablando.");
        }

        /// <summary>
        /// Detiene la animación de hablar del conejo y lo regresa a Idle.
        /// </summary>
        public void OnBunnyStopSpeaking()
        {
            bunnyController?.StopTalking();
        }

        /// <summary>
        /// Devuelve el tiempo actual de la llamada en segundos.
        /// Útil para tests y para mostrar estadísticas de sesión.
        /// </summary>
        public float GetCallDuration()
        {
            return _tiempoLlamada;
        }

        /// <summary>
        /// Devuelve el tiempo actual formateado como "MM:SS".
        /// </summary>
        public string GetCallDurationFormatted()
        {
            return FormatearTiempo(_tiempoLlamada);
        }

        // ─────────────────────────────────────────────
        // Manejadores de botones
        // ─────────────────────────────────────────────

        /// <summary>
        /// Callback del botón "Colgar".
        /// Finaliza la llamada activa, notifica al GameManager
        /// y navega de vuelta a HomeScene.
        /// </summary>
        private void OnBotonColgarPresionado()
        {
            Debug.Log("[VideoCallUIController] Botón de colgar presionado.");

            // Deshabilitar el botón para evitar doble-tap
            if (hangUpButton != null)
                hangUpButton.interactable = false;

            // Detener el timer
            DetenerTimer();

            // Detener el habla automática
            DetenerCoroutines();

            // Detener al conejo
            bunnyController?.StopTalking();

            // Actualizar estado de la llamada en la UI
            if (callStatusText != null)
                callStatusText.text = "Llamada finalizada";

            // Notificar al GameManager que la llamada terminó
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndCall();
            }

            // Navegar de vuelta a HomeScene
            if (AppSceneManager.Instance != null)
            {
                AppSceneManager.Instance.GoToHome();
            }
            else
            {
                Debug.LogError("[VideoCallUIController] AppSceneManager no encontrado. " +
                               "No se puede navegar a HomeScene.");
            }
        }

        // ─────────────────────────────────────────────
        // Utilidades privadas
        // ─────────────────────────────────────────────

        /// <summary>
        /// Detiene todas las coroutines activas del controlador.
        /// </summary>
        private void DetenerCoroutines()
        {
            if (_coroutineTimer != null)
            {
                StopCoroutine(_coroutineTimer);
                _coroutineTimer = null;
            }

            if (_coroutineAutoSpeak != null)
            {
                StopCoroutine(_coroutineAutoSpeak);
                _coroutineAutoSpeak = null;
            }

            _timerActivo = false;
        }

        /// <summary>
        /// Valida que las referencias críticas de UI estén asignadas.
        /// Muestra warnings en consola para las que falten.
        /// </summary>
        private void ValidarReferenciasUI()
        {
            if (hangUpButton == null)
                Debug.LogWarning("[VideoCallUIController] hangUpButton no asignado en el Inspector.");

            if (callTimerText == null)
                Debug.LogWarning("[VideoCallUIController] callTimerText no asignado en el Inspector.");

            if (bunnyNameText == null)
                Debug.LogWarning("[VideoCallUIController] bunnyNameText no asignado en el Inspector.");

            if (callStatusText == null)
                Debug.LogWarning("[VideoCallUIController] callStatusText no asignado en el Inspector.");

            if (bunnyController == null)
                Debug.LogWarning("[VideoCallUIController] bunnyController no asignado. " +
                                 "El conejo no reaccionará durante la llamada.");
        }
    }
}
