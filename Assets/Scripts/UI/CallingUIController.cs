using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ConejoPascua.Core;
using ConejoPascua.Bunny;

namespace ConejoPascua.UI
{
    /// <summary>
    /// CallingUIController - Controla la interfaz de la pantalla de "marcando...".
    /// Muestra una animación de puntos suspensivos mientras simula la conexión,
    /// y tras un tiempo determinado avanza automáticamente a la VideoCallScene.
    /// El usuario puede cancelar en cualquier momento con el botón correspondiente.
    /// </summary>
    public class CallingUIController : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Referencias UI
        // ─────────────────────────────────────────────

        [Header("Elementos de UI")]
        [Tooltip("Texto principal que muestra 'Llamando' con la animación de puntos.")]
        [SerializeField] private TextMeshProUGUI callingStatusText;

        [Tooltip("Texto secundario con el nombre del conejo al que se llama.")]
        [SerializeField] private TextMeshProUGUI bunnyNameText;

        [Tooltip("Botón para cancelar la llamada y regresar a HomeScene.")]
        [SerializeField] private Button cancelButton;

        [Tooltip("Imagen de fondo de la pantalla de llamada.")]
        [SerializeField] private Image backgroundImage;

        [Tooltip("Panel contenedor de los elementos de UI (para animaciones de entrada/salida).")]
        [SerializeField] private GameObject callingPanel;

        [Tooltip("Imagen para la previsualización pequeña del conejo mientras se está llamando.")]
        [SerializeField] private RawImage bunnyPreviewImage;

        // ─────────────────────────────────────────────
        // Referencias al conejo
        // ─────────────────────────────────────────────

        [Header("Conejo")]
        [Tooltip("Controlador del conejo en esta escena (animación de 'esperando').")]
        [SerializeField] private BunnyController bunnyController;

        // ─────────────────────────────────────────────
        // Configuración de comportamiento
        // ─────────────────────────────────────────────

        [Header("Configuración de Llamada")]
        [Tooltip("Segundos que tarda en conectar la llamada y pasar a VideoCallScene.")]
        [SerializeField] private float autoAdvanceDelay = 3.0f;

        [Tooltip("Texto base que se muestra mientras se marca (sin los puntos).")]
        [SerializeField] private string callingBaseText = "Llamando";

        [Tooltip("Número máximo de puntos suspensivos en la animación (1 a 5).")]
        [Range(1, 5)]
        [SerializeField] private int maxDots = 3;

        [Tooltip("Intervalo en segundos entre cada punto suspensivo.")]
        [Range(0.1f, 1.0f)]
        [SerializeField] private float dotsInterval = 0.4f;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Referencia a la coroutine de animación de puntos suspensivos.</summary>
        private Coroutine _coroutinePuntos;

        /// <summary>Referencia a la coroutine de auto-avance a VideoCall.</summary>
        private Coroutine _coroutineAutoAvance;

        /// <summary>Indica si la pantalla está activa y procesando lógica.</summary>
        private bool _estaActiva = false;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Validar referencias críticas
            if (cancelButton == null)
            {
                Debug.LogWarning("[CallingUIController] El botón de cancelar no está asignado en el Inspector.");
            }

            if (callingStatusText == null)
            {
                Debug.LogWarning("[CallingUIController] El texto de estado no está asignado en el Inspector.");
            }
        }

        private void Start()
        {
            // Marcar como activa
            _estaActiva = true;

            // Configurar el botón de cancelar
            ConfigurarBotonCancelar();

            // Mostrar el nombre del conejo si hay configuración disponible
            ConfigurarTextoBienvenida();

            // Iniciar la animación de puntos suspensivos
            IniciarAnimacionPuntos();

            // Iniciar el contador de auto-avance a VideoCall
            IniciarAutoAvance();

            // Indicar al conejo que entre en animación de "esperando"
            ConfigurarAnimacionConejo();

            Debug.Log("[CallingUIController] Pantalla de llamada iniciada.");
        }

        private void OnDestroy()
        {
            // Limpiar estado y coroutines al destruir la escena
            _estaActiva = false;
            DetenerTodasLasCoroutines();

            // Desregistrar el listener del botón para evitar referencias colgantes
            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveAllListeners();
            }

            Debug.Log("[CallingUIController] Pantalla de llamada destruida y coroutines detenidas.");
        }

        // ─────────────────────────────────────────────
        // Configuración inicial
        // ─────────────────────────────────────────────

        /// <summary>
        /// Registra el listener del botón de cancelar.
        /// Al pulsarlo, se cancela la llamada y se regresa a HomeScene.
        /// </summary>
        private void ConfigurarBotonCancelar()
        {
            if (cancelButton == null) return;

            cancelButton.onClick.RemoveAllListeners();
            cancelButton.onClick.AddListener(OnCancelButtonPressed);

            Debug.Log("[CallingUIController] Botón de cancelar configurado.");
        }

        /// <summary>
        /// Muestra el nombre del conejo en el texto secundario si está disponible.
        /// </summary>
        private void ConfigurarTextoBienvenida()
        {
            if (bunnyNameText == null) return;

            // Intentar obtener el nombre del conejo desde el GameManager o un valor por defecto
            bunnyNameText.text = "Conejito Pascua";

            Debug.Log("[CallingUIController] Texto de bienvenida configurado.");
        }

        /// <summary>
        /// Le indica al BunnyController que use la animación de "esperando".
        /// El conejo estará en Idle mientras suena la llamada.
        /// </summary>
        private void ConfigurarAnimacionConejo()
        {
            if (bunnyController == null)
            {
                // Intentar encontrar el BunnyController en la escena automáticamente
                bunnyController = FindObjectOfType<BunnyController>();
            }

            if (bunnyController != null)
            {
                // Durante la marcación, el conejo está en idle/esperando
                bunnyController.SetEmotion(ConejoPascua.Data.BunnyEmotion.Idle);
                Debug.Log("[CallingUIController] Conejo configurado en animación de espera (Idle).");
            }
            else
            {
                Debug.Log("[CallingUIController] No se encontró BunnyController en la escena.");
            }
        }

        // ─────────────────────────────────────────────
        // Animación de puntos suspensivos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Inicia la coroutine que anima los puntos suspensivos en el texto de estado.
        /// </summary>
        private void IniciarAnimacionPuntos()
        {
            if (callingStatusText == null) return;

            if (_coroutinePuntos != null)
                StopCoroutine(_coroutinePuntos);

            _coroutinePuntos = StartCoroutine(AnimarPuntosSuspensivos());
        }

        /// <summary>
        /// Coroutine que actualiza el texto de estado ciclando entre:
        /// "Llamando", "Llamando.", "Llamando..", "Llamando..."
        /// El ciclo se repite indefinidamente hasta que se detenga externamente.
        /// </summary>
        private IEnumerator AnimarPuntosSuspensivos()
        {
            int contadorPuntos = 0;

            while (_estaActiva)
            {
                // Construir el string con la cantidad actual de puntos
                string puntos = new string('.', contadorPuntos);
                callingStatusText.text = callingBaseText + puntos;

                // Esperar el intervalo configurado antes del siguiente punto
                yield return new WaitForSeconds(dotsInterval);

                // Avanzar el contador, volver a 0 cuando llega al máximo
                contadorPuntos = (contadorPuntos + 1) % (maxDots + 1);
            }

            _coroutinePuntos = null;
        }

        // ─────────────────────────────────────────────
        // Auto-avance a VideoCall
        // ─────────────────────────────────────────────

        /// <summary>
        /// Inicia la coroutine que espera el tiempo configurado y
        /// avanza automáticamente a la VideoCallScene.
        /// </summary>
        private void IniciarAutoAvance()
        {
            if (_coroutineAutoAvance != null)
                StopCoroutine(_coroutineAutoAvance);

            _coroutineAutoAvance = StartCoroutine(AutoAvanzarAVideoCall());
        }

        /// <summary>
        /// Coroutine que espera el delay configurado y luego navega a VideoCallScene.
        /// Simula el tiempo que tarda en "conectar" la llamada.
        /// </summary>
        private IEnumerator AutoAvanzarAVideoCall()
        {
            Debug.Log($"[CallingUIController] Auto-avance a VideoCall en {autoAdvanceDelay} segundos...");

            yield return new WaitForSeconds(autoAdvanceDelay);

            // Verificar que la pantalla todavía está activa antes de navegar
            if (!_estaActiva)
            {
                Debug.Log("[CallingUIController] Auto-avance cancelado (pantalla ya no está activa).");
                yield break;
            }

            // Informar al GameManager que la llamada comenzó
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartCall();
            }

            _coroutineAutoAvance = null;

            // Navegar a la VideoCallScene
            Debug.Log("[CallingUIController] Conectado. Avanzando a VideoCallScene...");
            ProcederAVideoCall();
        }

        // ─────────────────────────────────────────────
        // Handlers de botones
        // ─────────────────────────────────────────────

        /// <summary>
        /// Callback del botón "Cancelar".
        /// Detiene todas las coroutines y regresa a HomeScene.
        /// </summary>
        private void OnCancelButtonPressed()
        {
            if (!_estaActiva)
            {
                Debug.Log("[CallingUIController] Botón cancelar ignorado: la pantalla ya no está activa.");
                return;
            }

            Debug.Log("[CallingUIController] Llamada cancelada por el usuario.");

            // Marcar como inactiva para detener las coroutines
            _estaActiva = false;
            DetenerTodasLasCoroutines();

            // Navegar de vuelta a HomeScene
            ProcederAHome();
        }

        // ─────────────────────────────────────────────
        // Navegación
        // ─────────────────────────────────────────────

        /// <summary>
        /// Navega a la VideoCallScene a través del AppSceneManager.
        /// </summary>
        private void ProcederAVideoCall()
        {
            if (AppSceneManager.Instance != null)
            {
                AppSceneManager.Instance.GoToVideoCall();
            }
            else
            {
                Debug.LogError("[CallingUIController] AppSceneManager no encontrado. " +
                               "No se puede navegar a VideoCallScene.");
            }
        }

        /// <summary>
        /// Navega a la HomeScene a través del AppSceneManager.
        /// </summary>
        private void ProcederAHome()
        {
            if (AppSceneManager.Instance != null)
            {
                AppSceneManager.Instance.GoToHome();
            }
            else
            {
                Debug.LogError("[CallingUIController] AppSceneManager no encontrado. " +
                               "No se puede navegar a HomeScene.");
            }
        }

        // ─────────────────────────────────────────────
        // Utilidades
        // ─────────────────────────────────────────────

        /// <summary>
        /// Detiene todas las coroutines activas de este controlador.
        /// </summary>
        private void DetenerTodasLasCoroutines()
        {
            if (_coroutinePuntos != null)
            {
                StopCoroutine(_coroutinePuntos);
                _coroutinePuntos = null;
            }

            if (_coroutineAutoAvance != null)
            {
                StopCoroutine(_coroutineAutoAvance);
                _coroutineAutoAvance = null;
            }
        }

        // ─────────────────────────────────────────────
        // Métodos públicos de utilidad (para testing)
        // ─────────────────────────────────────────────

        /// <summary>
        /// Devuelve el texto actual del estado de llamada (útil para tests).
        /// </summary>
        public string GetCallingStatusText()
        {
            return callingStatusText != null ? callingStatusText.text : string.Empty;
        }

        /// <summary>
        /// Devuelve si la pantalla está actualmente activa y procesando.
        /// </summary>
        public bool EstaActiva => _estaActiva;

        /// <summary>
        /// Devuelve el tiempo de auto-avance configurado (útil para tests).
        /// </summary>
        public float GetAutoAdvanceDelay()
        {
            return autoAdvanceDelay;
        }
    }
}
