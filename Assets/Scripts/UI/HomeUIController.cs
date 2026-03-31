using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ConejoPascua.Core;
using ConejoPascua.Bunny;
using ConejoPascua.Data;

namespace ConejoPascua.UI
{
    /// <summary>
    /// HomeUIController - Controlador de la interfaz de la pantalla principal (HomeScene).
    /// UI estilo Google Meet para niños: botón gigante "LLAMAR CONEJO" con pulse,
    /// settings PIN pequeño, colores pasteles y transiciones suaves.
    /// </summary>
    public class HomeUIController : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Referencias UI
        // ─────────────────────────────────────────────

        [Header("Elementos de UI Principal")]
        [Tooltip("Botón principal gigante para iniciar la llamada al conejo.")]
        [SerializeField] private Button callButton;

        [Tooltip("Imagen del botón de llamar (para aplicar colores).")]
        [SerializeField] private Image callButtonImage;

        [Tooltip("Texto del título de bienvenida (TextMeshPro).")]
        [SerializeField] private TextMeshProUGUI titleText;

        [Tooltip("Imagen de fondo de la pantalla principal.")]
        [SerializeField] private Image backgroundImage;

        [Tooltip("Texto del botón de llamar (para animarlo opcionalmente).")]
        [SerializeField] private TextMeshProUGUI callButtonText;

        [Header("Settings PIN (Esquina)")]
        [Tooltip("Botón pequeño para acceder a la configuración (usualmente con un PIN).")]
        [SerializeField] private Button settingsButton;

        [Tooltip("Imagen del icono de settings.")]
        [SerializeField] private Image settingsIcon;

        [Tooltip("Panel de entrada de PIN (se activa al presionar settings).")]
        [SerializeField] private GameObject pinPanel;

        [Header("Canvas Group (para transiciones)")]
        [Tooltip("CanvasGroup para fade-in de toda la UI.")]
        [SerializeField] private CanvasGroup mainCanvasGroup;

        // ─────────────────────────────────────────────
        // Referencias de lógica
        // ─────────────────────────────────────────────

        [Header("Referencia al Conejo")]
        [Tooltip("Controlador del conejo presente en esta escena.")]
        [SerializeField] private BunnyController bunnyController;

        [Header("Configuración de Estilos")]
        [Tooltip("Configuración de UI (colores, tamaños, animaciones).")]
        [SerializeField] private UIConfig uiConfig;

        // ─────────────────────────────────────────────
        // Configuración de texto
        // ─────────────────────────────────────────────

        [Header("Configuración de Texto")]
        [Tooltip("Texto que se muestra en el título de bienvenida.")]
        [SerializeField] private string welcomeTitle = "¡Hola! ¿Quieres hablar con el Conejito?";

        [Tooltip("Texto que se muestra en el botón de llamar.")]
        [SerializeField] private string callButtonLabel = "LLAMAR CONEJO";

        // ─────────────────────────────────────────────
        // Configuración de animación del botón
        // ─────────────────────────────────────────────

        [Header("Animación del Botón")]
        [Tooltip("Si es true, el botón de llamar hace una animación de pulso para atraer la atención.")]
        [SerializeField] private bool animateCallButton = true;

        [Tooltip("Escala máxima del pulso del botón (1.0 = tamaño normal).")]
        [Range(1.0f, 1.3f)]
        [SerializeField] private float buttonPulseScale = 1.15f;

        [Tooltip("Velocidad del pulso del botón.")]
        [Range(0.5f, 3.0f)]
        [SerializeField] private float buttonPulseSpeed = 0.8f;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Coroutine de animación del botón.</summary>
        private Coroutine _coroutineAnimacionBoton;

        /// <summary>Indica si el botón de llamar ya fue presionado (evita doble tap).</summary>
        private bool _llamadaIniciada = false;

        /// <summary>Indica si la UI ya hizo su entrada animada.</summary>
        private bool _entryAnimationCompleted = false;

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
            // Aplicar estilos de UIConfig
            AplicarEstilosUI();

            // Inicializar textos de la UI
            InicializarTextos();

            // Configurar listener del botón de llamar
            ConfigurarBotonLlamar();

            // Configurar listener del botón de configuración
            ConfigurarBotonSettings();

            // Ocultar panel de PIN por defecto
            if (pinPanel != null)
                pinPanel.SetActive(false);

            // Activar animación idle del conejo al entrar a HomeScene
            IniciarAnimacionIdle();

            // Resetear flag de llamada iniciada
            _llamadaIniciada = false;

            // Iniciar animación de entrada
            StartCoroutine(AnimacionEntrada());

            Debug.Log("[HomeUIController] Start completado. Pantalla principal lista.");
        }

        /// <summary>
        /// Animación de entrada suave cuando se carga la escena.
        /// </summary>
        private IEnumerator AnimacionEntrada()
        {
            // Preparar UI para fade in
            if (mainCanvasGroup != null)
            {
                mainCanvasGroup.alpha = 0f;
            }

            // Esconder el botón para pop in
            if (callButton != null)
            {
                callButton.transform.localScale = Vector3.zero;
            }

            // Pequeña pausa antes de la animación
            yield return new WaitForSeconds(0.1f);

            // Fade in del canvas
            if (mainCanvasGroup != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.FadeIn(mainCanvasGroup, 0.4f);
            }
            else if (mainCanvasGroup != null)
            {
                mainCanvasGroup.alpha = 1f;
            }

            yield return new WaitForSeconds(0.2f);

            // Pop in del botón gigante
            if (callButton != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.PopIn(callButton.transform, 0.5f, () =>
                {
                    _entryAnimationCompleted = true;
                    // Iniciar animación de pulso después del pop in
                    if (animateCallButton)
                    {
                        _coroutineAnimacionBoton = StartCoroutine(AnimarPulsoBotonMejorado());
                    }
                });
            }
            else if (callButton != null)
            {
                callButton.transform.localScale = Vector3.one;
                _entryAnimationCompleted = true;
                if (animateCallButton)
                {
                    _coroutineAnimacionBoton = StartCoroutine(AnimarPulsoBotonMejorado());
                }
            }
        }

        /// <summary>
        /// Aplica los estilos de UIConfig a los elementos de la UI.
        /// </summary>
        private void AplicarEstilosUI()
        {
            if (uiConfig == null)
            {
                Debug.LogWarning("[HomeUIController] UIConfig no asignado. Usando estilos por defecto.");
                return;
            }

            // Aplicar color al fondo
            if (backgroundImage != null)
            {
                backgroundImage.color = uiConfig.azulFondo;
            }

            // Aplicar color al botón de llamar (rosa pastel)
            if (callButtonImage != null)
            {
                callButtonImage.color = uiConfig.rosaPastel;
            }

            // Aplicar tamaño de fuente al título
            if (titleText != null)
            {
                titleText.fontSize = uiConfig.tituloFontSize;
                titleText.color = uiConfig.textoOscuro;
            }

            // Aplicar tamaño de fuente al texto del botón
            if (callButtonText != null)
            {
                callButtonText.fontSize = uiConfig.botonFontSize;
            }

            // Aplicar configuración de pulso
            buttonPulseScale = uiConfig.pulsarEscalaMax;
            buttonPulseSpeed = uiConfig.pulsarVelocidad;

            Debug.Log("[HomeUIController] Estilos de UIConfig aplicados.");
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
        /// Navega a CallingScene con protección contra doble tap y animación de presionar.
        /// </summary>
        private void OnCallButtonPressed()
        {
            // Protección contra doble pulsación rápida (común en pantallas táctiles con niños)
            if (_llamadaIniciada)
            {
                Debug.Log("[HomeUIController] Botón de llamar presionado pero la llamada ya se inició.");
                return;
            }

            // Esperar a que la animación de entrada termine
            if (!_entryAnimationCompleted)
            {
                Debug.Log("[HomeUIController] Esperando a que la animación de entrada termine.");
                return;
            }

            _llamadaIniciada = true;

            // Deshabilitar el botón visualmente para dar feedback al niño
            if (callButton != null)
                callButton.interactable = false;

            Debug.Log("[HomeUIController] Botón de llamar presionado. Animando y navegando a CallingScene...");

            // Iniciar animación de presionar y luego navegar
            StartCoroutine(AnimacionBotonPresionado());
        }

        /// <summary>
        /// Callback del botón "Settings".
        /// Abre el panel de entrada de PIN para acceso parental.
        /// </summary>
        private void OnSettingsButtonPressed()
        {
            Debug.Log("[HomeUIController] Botón de Settings presionado. Mostrando panel de PIN.");

            // Efecto de presionar el botón de settings
            if (settingsButton != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.ButtonPress(settingsButton.transform, 0.9f, 0.08f);
            }

            // Mostrar panel de PIN
            TogglePinPanel(true);
        }

        /// <summary>
        /// Cierra el panel de PIN (llamado por botón de cerrar dentro del panel).
        /// </summary>
        public void ClosePinPanel()
        {
            TogglePinPanel(false);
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

        /// <summary>
        /// Versión mejorada del pulso con EaseOutElastic para efecto más bouncy y atractivo para niños.
        /// </summary>
        private IEnumerator AnimarPulsoBotonMejorado()
        {
            if (callButton == null) yield break;

            Transform botonTransform = callButton.transform;
            Vector3 escalaBase = Vector3.one;
            float tiempo = 0f;

            Debug.Log("[HomeUIController] Animación de pulso mejorada del botón iniciada.");

            while (true)
            {
                tiempo += Time.deltaTime * buttonPulseSpeed;

                // Función de pulso suave con breathing effect
                float pulso = 1f + (buttonPulseScale - 1f) * (Mathf.Sin(tiempo * Mathf.PI * 2f) * 0.5f + 0.5f);
                botonTransform.localScale = escalaBase * pulso;

                yield return null;
            }
        }

        /// <summary>
        /// Muestra u oculta el panel de PIN con animación.
        /// </summary>
        public void TogglePinPanel(bool mostrar)
        {
            if (pinPanel == null) return;

            if (mostrar)
            {
                pinPanel.SetActive(true);
                CanvasGroup pinCanvasGroup = pinPanel.GetComponent<CanvasGroup>();
                if (pinCanvasGroup != null && UITransitionManager.Instance != null)
                {
                    UITransitionManager.Instance.FadeIn(pinCanvasGroup, 0.3f);
                }
            }
            else
            {
                CanvasGroup pinCanvasGroup = pinPanel.GetComponent<CanvasGroup>();
                if (pinCanvasGroup != null && UITransitionManager.Instance != null)
                {
                    UITransitionManager.Instance.FadeOut(pinCanvasGroup, 0.2f, onComplete: () =>
                    {
                        pinPanel.SetActive(false);
                    });
                }
                else
                {
                    pinPanel.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Efecto de presionar el botón antes de navegar.
        /// </summary>
        private IEnumerator AnimacionBotonPresionado()
        {
            if (callButton == null) yield break;

            // Detener el pulso
            if (_coroutineAnimacionBoton != null)
            {
                StopCoroutine(_coroutineAnimacionBoton);
                _coroutineAnimacionBoton = null;
            }

            Transform botonTransform = callButton.transform;

            // Usar UITransitionManager si está disponible
            if (UITransitionManager.Instance != null)
            {
                yield return UITransitionManager.Instance.ButtonPress(botonTransform, 0.92f, 0.1f);
            }
            else
            {
                // Fallback: animación manual
                Vector3 escalaOriginal = Vector3.one;
                Vector3 escalaPresionada = escalaOriginal * 0.92f;

                float duracion = 0.1f;
                float tiempo = 0f;

                // Scale down
                while (tiempo < duracion)
                {
                    tiempo += Time.deltaTime;
                    botonTransform.localScale = Vector3.Lerp(escalaOriginal, escalaPresionada, tiempo / duracion);
                    yield return null;
                }

                // Scale up
                tiempo = 0f;
                while (tiempo < duracion)
                {
                    tiempo += Time.deltaTime;
                    botonTransform.localScale = Vector3.Lerp(escalaPresionada, escalaOriginal, tiempo / duracion);
                    yield return null;
                }
            }

            // Navegar a CallingScene
            if (AppSceneManager.Instance != null)
            {
                AppSceneManager.Instance.GoToCalling();
            }
        }
    }
}
