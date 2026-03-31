using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ConejoPascua.Core;
using ConejoPascua.Bunny;

namespace ConejoPascua.UI
{
    /// <summary>
    /// HomeUIController - Controlador de la interfaz de la pantalla principal (HomeScene).
    /// Gestiona el botón "Llamar al Conejo", el título de bienvenida y la animación
    /// idle del conejo mientras el niño está en la pantalla de inicio.
    /// </summary>
    public class HomeUIController : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Referencias UI
        // ─────────────────────────────────────────────

        [Header("Elementos de UI")]
        [Tooltip("Botón principal para iniciar la llamada al conejo.")]
        [SerializeField] private Button callButton;

        [Tooltip("Texto del título de bienvenida (TextMeshPro).")]
        [SerializeField] private TextMeshProUGUI titleText;

        [Tooltip("Imagen de fondo de la pantalla principal.")]
        [SerializeField] private Image backgroundImage;

        [Tooltip("Texto del botón de llamar (para animarlo opcionalmente).")]
        [SerializeField] private TextMeshProUGUI callButtonText;

        [Tooltip("Botón para acceder a la configuración (usualmente con un PIN).")]
        [SerializeField] private Button settingsButton;

        // ─────────────────────────────────────────────
        // Referencias de lógica
        // ─────────────────────────────────────────────

        [Header("Referencia al Conejo")]
        [Tooltip("Controlador del conejo presente en esta escena.")]
        [SerializeField] private BunnyController bunnyController;

        // ─────────────────────────────────────────────
        // Configuración de texto
        // ─────────────────────────────────────────────

        [Header("Configuración de Texto")]
        [Tooltip("Texto que se muestra en el título de bienvenida.")]
        [SerializeField] private string welcomeTitle = "¡Bienvenido a la videollamada con el Conejo de Pascua!";

        [Tooltip("Texto que se muestra en el botón de llamar.")]
        [SerializeField] private string callButtonLabel = "📞 LLAMAR CONEJO";

        // ─────────────────────────────────────────────
        // Configuración de animación del botón
        // ─────────────────────────────────────────────

        [Header("Animación del Botón")]
        [Tooltip("Si es true, el botón de llamar hace una animación de pulso para atraer la atención.")]
        [SerializeField] private bool animateCallButton = true;

        [Tooltip("Escala máxima del pulso del botón (1.0 = tamaño normal).")]
        [Range(1.0f, 1.3f)]
        [SerializeField] private float buttonPulseScale = 1.1f;

        [Tooltip("Velocidad del pulso del botón.")]
        [Range(0.5f, 3.0f)]
        [SerializeField] private float buttonPulseSpeed = 1.2f;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Coroutine de animación del botón.</summary>
        private Coroutine _coroutineAnimacionBoton;

        /// <summary>Indica si el botón de llamar ya fue presionado (evita doble tap).</summary>
        private bool _llamadaIniciada = false;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Validar referencias críticas y buscarlas automáticamente si faltan
            if (callButton == null)
            {
                // Buscar por nombre común en la escena
                GameObject callButtonGO = GameObject.Find("CallButton");
                if (callButtonGO != null)
                    callButton = callButtonGO.GetComponent<Button>();
            }

            if (bunnyController == null)
            {
                bunnyController = FindObjectOfType<BunnyController>();
            }

            if (callButton == null)
                Debug.LogWarning("[HomeUIController] No se encontró el botón de llamar. " +
                                 "Asígnalo en el Inspector o crea un GameObject llamado \'CallButton\'.");

            if (settingsButton == null)
            {
                // Buscar por nombre común en la escena
                GameObject settingsButtonGO = GameObject.Find("SettingsButton");
                if (settingsButtonGO != null)
                    settingsButton = settingsButtonGO.GetComponent<Button>();
                if (settingsButton == null)
                    Debug.LogWarning("[HomeUIController] No se encontró el botón de configuración. Asígnalo en el Inspector o crea un GameObject llamado \'SettingsButton\'.");
            }

            Debug.Log("[HomeUIController] Awake completado.");
        }

        private void Start()
        {
            // Inicializar textos de la UI
            InicializarTextos();

            // Configurar listener del botón de llamar
            ConfigurarBotonLlamar();

            // Configurar listener del botón de configuración
            ConfigurarBotonSettings();

            // Activar animación idle del conejo al entrar a HomeScene
            IniciarAnimacionIdle();

            // Iniciar animación de pulso del botón si está habilitada
            if (animateCallButton && callButton != null)
            {
                _coroutineAnimacionBoton = StartCoroutine(AnimarPulsoBoton());
            }

            // Resetear flag de llamada iniciada
            _llamadaIniciada = false;

            Debug.Log("[HomeUIController] Start completado. Pantalla principal lista.");
        }

        private void OnDestroy()
        {
            // Desregistrar listener del botón para evitar memory leaks
            if (callButton != null)
            {
                callButton.onClick.RemoveListener(OnCallButtonPressed);
            }
            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveListener(OnSettingsButtonPressed);
            }

            // Detener coroutines activas
            if (_coroutineAnimacionBoton != null)
            {
                StopCoroutine(_coroutineAnimacionBoton);
                _coroutineAnimacionBoton = null;
            }

            Debug.Log("[HomeUIController] OnDestroy: listeners y coroutines limpiados.");
        }

        // ─────────────────────────────────────────────
        // Métodos privados de inicialización
        // ─────────────────────────────────────────────

        /// <summary>
        /// Asigna los textos iniciales a los elementos de la UI.
        /// </summary>
        private void InicializarTextos()
        {
            if (titleText != null)
            {
                titleText.text = welcomeTitle;
            }
            else
            {
                Debug.LogWarning("[HomeUIController] titleText no asignado. El título no se mostrará.");
            }

            if (callButtonText != null)
            {
                callButtonText.text = callButtonLabel;
            }
        }

        /// <summary>
        /// Registra el listener del botón de llamar.
        /// Añade el método OnCallButtonPressed al evento onClick.
        /// </summary>
        private void ConfigurarBotonLlamar()
        {
            if (callButton == null)
            {
                Debug.LogError("[HomeUIController] No se puede configurar el botón: referencia nula.");
                return;
            }

            // Limpiar listeners previos para evitar suscripciones duplicadas
            callButton.onClick.RemoveAllListeners();
            callButton.onClick.AddListener(OnCallButtonPressed);

            Debug.Log("[HomeUIController] Botón de llamar configurado correctamente.");
        }

        /// <summary>
        /// Registra el listener del botón de configuración.
        /// Añade el método OnSettingsButtonPressed al evento onClick.
        /// </summary>
        private void ConfigurarBotonSettings()
        {
            if (settingsButton == null)
            {
                Debug.LogWarning("[HomeUIController] No se puede configurar el botón de configuración: referencia nula.");
                return;
            }

            // Limpiar listeners previos para evitar suscripciones duplicadas
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(OnSettingsButtonPressed);

            Debug.Log("[HomeUIController] Botón de configuración configurado correctamente.");
        }

        /// <summary>
        /// Indica al BunnyController que inicie la animación idle
        /// mientras el niño está en la pantalla principal.
        /// </summary>
        private void IniciarAnimacionIdle()
        {
            if (bunnyController != null)
            {
                bunnyController.SetEmotion(ConejoPascua.Data.BunnyEmotion.Idle);
                Debug.Log("[HomeUIController] Animación idle del conejo iniciada.");
            }
            else
            {
                Debug.LogWarning("[HomeUIController] BunnyController no disponible en HomeScene. " +
                                 "El conejo no animará.");
            }
        }

        // ─────────────────────────────────────────────
        // Manejadores de eventos UI
        // ─────────────────────────────────────────────

        /// <summary>
        /// Callback del botón "Llamar al Conejo".
        /// Navega a CallingScene con protección contra doble tap.
        /// </summary>
        private void OnCallButtonPressed()
        {
            // Protección contra doble pulsación rápida (común en pantallas táctiles con niños)
            if (_llamadaIniciada)
            {
                Debug.Log("[HomeUIController] Botón de llamar presionado pero la llamada ya se inició.");
                return;
            }

            _llamadaIniciada = true;

            // Deshabilitar el botón visualmente para dar feedback al niño
            if (callButton != null)
                callButton.interactable = false;

            // Detener animación de pulso
            if (_coroutineAnimacionBoton != null)
            {
                StopCoroutine(_coroutineAnimacionBoton);
                _coroutineAnimacionBoton = null;
            }

            // Restaurar escala del botón
            if (callButton != null)
                callButton.transform.localScale = Vector3.one;

            Debug.Log("[HomeUIController] Botón de llamar presionado. Navegando a CallingScene...");

            // Navegar a la escena de marcación
            if (AppSceneManager.Instance != null)
            {
                AppSceneManager.Instance.GoToCalling();
            }
            else
            {
                Debug.LogError("[HomeUIController] AppSceneManager no encontrado. " +
                               "¿Está presente en la escena?");
            }
        }

        /// <summary>
        /// Callback del botón \"Settings\".
        /// Por ahora, solo registra un mensaje. En el futuro, podría abrir un panel de configuración con PIN.
        /// </summary>
        private void OnSettingsButtonPressed()
        {
            Debug.Log("[HomeUIController] Botón de Settings presionado. Implementar lógica de PIN/configuración.");
            // TODO: Implementar lógica para abrir un panel de configuración con entrada de PIN.
        }

        // ─────────────────────────────────────────────
        // Métodos públicos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Habilita o deshabilita el botón de llamar desde código externo.
        /// Útil si se necesita bloquear la interacción temporalmente.
        /// </summary>
        /// <param name="habilitado">True para habilitar, false para deshabilitar.</param>
        public void SetCallButtonEnabled(bool habilitado)
        {
            if (callButton != null)
            {
                callButton.interactable = habilitado;
                Debug.Log($"[HomeUIController] Botón de llamar {(habilitado ? "habilitado" : "deshabilitado")}.");
            }
        }

        /// <summary>
        /// Actualiza el texto del título de bienvenida en tiempo de ejecución.
        /// </summary>
        /// <param name="nuevoTitulo">El nuevo texto a mostrar.</param>
        public void SetTitleText(string nuevoTitulo)
        {
            if (titleText != null)
                titleText.text = nuevoTitulo;
        }

        // ─────────────────────────────────────────────
        // Coroutines
        // ─────────────────────────────────────────────

        /// <summary>
        /// Coroutine que anima el botón de llamar con un efecto de pulso suave.
        /// El botón crece y decrece para atraer la atención del niño.
        /// </summary>
        private IEnumerator AnimarPulsoBoton()
        {
            if (callButton == null) yield break;

            Transform botonTransform = callButton.transform;
            Vector3 escalaOriginal   = botonTransform.localScale;
            Vector3 escalaMaxima     = escalaOriginal * buttonPulseScale;

            Debug.Log("[HomeUIController] Animación de pulso del botón iniciada.");

            while (true)
            {
                // Fase de crecimiento (escala normal → escala máxima)
                float tiempoTranscurrido = 0f;
                float duracionMedio = 1f / buttonPulseSpeed;

                while (tiempoTranscurrido < duracionMedio)
                {
                    tiempoTranscurrido += Time.deltaTime;
                    float progreso = tiempoTranscurrido / duracionMedio;
                    // Curva suave con SmoothStep
                    float factorSuave = Mathf.SmoothStep(0f, 1f, progreso);
                    botonTransform.localScale = Vector3.Lerp(escalaOriginal, escalaMaxima, factorSuave);
                    yield return null;
                }

                // Fase de reducción (escala máxima → escala normal)
                tiempoTranscurrido = 0f;
                while (tiempoTranscurrido < duracionMedio)
                {
                    tiempoTranscurrido += Time.deltaTime;
                    float progreso = tiempoTranscurrido / duracionMedio;
                    float factorSuave = Mathf.SmoothStep(0f, 1f, progreso);
                    botonTransform.localScale = Vector3.Lerp(escalaMaxima, escalaOriginal, factorSuave);
                    yield return null;
                }

                // Pausa entre pulsos para que no sea demasiado frenético
                yield return new WaitForSeconds(0.4f);
            }
        }
    }
}
