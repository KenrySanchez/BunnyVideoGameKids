using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ConejoPascua.Core;
using ConejoPascua.Bunny;
using ConejoPascua.Data;

namespace ConejoPascua.UI
{
    /// <summary>
    /// VideoCallUIController - Controlador de la interfaz de videollamada estilo Google Meet para niños.
    /// Layout: 70% Bunny grande, 25% webcam PiP, barra inferior con controles.
    /// Colores pasteles, botones gigantes y animaciones suaves.
    /// </summary>
    public class VideoCallUIController : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Referencias UI - Layout Principal
        // ─────────────────────────────────────────────

        [Header("Área del Bunny (70%)")]
        [Tooltip("Container principal del Bunny (ocupa 70% de la pantalla).")]
        [SerializeField] private RectTransform bunnyContainer;

        [Tooltip("Imagen de fondo del área del Bunny.")]
        [SerializeField] private Image bunnyBackgroundImage;

        [Header("Picture-in-Picture Webcam (25%)")]
        [Tooltip("Container del PiP de webcam del niño.")]
        [SerializeField] private RectTransform webcamPiPContainer;

        [Tooltip("RawImage para mostrar la webcam del niño.")]
        [SerializeField] private RawImage webcamDisplay;

        [Tooltip("Borde decorativo del PiP.")]
        [SerializeField] private Image pipBorderImage;

        [Tooltip("Texto placeholder cuando no hay webcam.")]
        [SerializeField] private TextMeshProUGUI webcamPlaceholderText;

        [Header("Barra de Controles Inferior")]
        [Tooltip("Panel de la barra inferior con los controles.")]
        [SerializeField] private RectTransform bottomControlBar;

        [Tooltip("Botón de micrófono (toggle on/off).")]
        [SerializeField] private Button micButton;

        [Tooltip("Imagen del botón de micrófono.")]
        [SerializeField] private Image micButtonImage;

        [Tooltip("Icono de micrófono activado.")]
        [SerializeField] private Image micOnIcon;

        [Tooltip("Icono de micrófono desactivado.")]
        [SerializeField] private Image micOffIcon;

        [Tooltip("Botón para iniciar juegos/interacciones.")]
        [SerializeField] private Button playButton;

        [Tooltip("Imagen del botón de jugar.")]
        [SerializeField] private Image playButtonImage;

        [Tooltip("Botón grande rojo para colgar la videollamada.")]
        [SerializeField] private Button hangUpButton;

        [Tooltip("Imagen del botón de colgar.")]
        [SerializeField] private Image hangUpButtonImage;

        [Header("Información de Llamada")]
        [Tooltip("Texto que muestra el tiempo transcurrido de la videollamada (formato MM:SS).")]
        [SerializeField] private TextMeshProUGUI callTimerText;

        [Tooltip("Texto con el nombre del conejo que aparece durante la llamada.")]
        [SerializeField] private TextMeshProUGUI bunnyNameText;

        [Tooltip("Texto de estado de la llamada (ej: 'Videollamada activa').")]
        [SerializeField] private TextMeshProUGUI callStatusText;

        [Tooltip("Imagen de fondo de la escena de videollamada.")]
        [SerializeField] private Image backgroundImage;

        [Tooltip("Panel que contiene los controles de la llamada (legacy).")]
        [SerializeField] private GameObject callControlsPanel;

        [Header("Canvas Group")]
        [Tooltip("CanvasGroup para transiciones de la UI.")]
        [SerializeField] private CanvasGroup mainCanvasGroup;

        [Header("Configuración de Estilos")]
        [Tooltip("Configuración de UI (colores, tamaños, animaciones).")]
        [SerializeField] private UIConfig uiConfig;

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

        /// <summary>Estado del micrófono (true = activado).</summary>
        private bool _micEnabled = true;

        /// <summary>Indica si la animación de entrada se completó.</summary>
        private bool _entryAnimationCompleted = false;

        /// <summary>Indica si la llamada está finalizando.</summary>
        private bool _isHangingUp = false;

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
            // Aplicar estilos de UIConfig
            AplicarEstilosUI();

            // Configurar botones
            ConfigurarBotonColgar();
            ConfigurarBotonMic();
            ConfigurarBotonPlay();

            // Configurar textos iniciales
            ConfigurarUI();

            // Configurar layout responsive
            ConfigurarLayoutResponsive();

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

            // Animación de entrada
            StartCoroutine(AnimacionEntrada());

            Debug.Log("[VideoCallUIController] Escena de videollamada iniciada.");
        }

        /// <summary>
        /// Aplica los estilos de UIConfig a los elementos de la UI.
        /// </summary>
        private void AplicarEstilosUI()
        {
            if (uiConfig == null)
            {
                Debug.LogWarning("[VideoCallUIController] UIConfig no asignado. Usando estilos por defecto.");
                return;
            }

            // Fondo principal
            if (backgroundImage != null)
            {
                backgroundImage.color = uiConfig.azulFondo;
            }

            // Área del Bunny
            if (bunnyBackgroundImage != null)
            {
                bunnyBackgroundImage.color = uiConfig.blancoCremoso;
            }

            // Botón de colgar (rojo)
            if (hangUpButtonImage != null)
            {
                hangUpButtonImage.color = uiConfig.rojoColgar;
            }

            // Botón de mic (verde cuando activo)
            if (micButtonImage != null)
            {
                micButtonImage.color = uiConfig.verdePastel;
            }

            // Botón de jugar (púrpura)
            if (playButtonImage != null)
            {
                playButtonImage.color = uiConfig.purpuraPastel;
            }

            // Borde del PiP
            if (pipBorderImage != null)
            {
                pipBorderImage.color = uiConfig.dorado;
            }

            // Textos
            if (callTimerText != null)
            {
                callTimerText.fontSize = uiConfig.timerFontSize;
                callTimerText.color = uiConfig.textoOscuro;
            }

            if (bunnyNameText != null)
            {
                bunnyNameText.color = uiConfig.verdePastel;
            }

            Debug.Log("[VideoCallUIController] Estilos de UIConfig aplicados.");
        }

        /// <summary>
        /// Configura el layout responsive basado en la resolución de pantalla.
        /// </summary>
        private void ConfigurarLayoutResponsive()
        {
            if (uiConfig == null) return;

            Vector2 screenSize = new Vector2(Screen.width, Screen.height);

            // Configurar tamaño del área del Bunny
            if (bunnyContainer != null)
            {
                Vector2 bunnySize = uiConfig.CalculateBunnyAreaSize(screenSize);
                bunnyContainer.sizeDelta = bunnySize;
            }

            // Configurar tamaño del PiP de webcam
            if (webcamPiPContainer != null)
            {
                Vector2 pipSize = uiConfig.CalculatePiPSize(screenSize);
                webcamPiPContainer.sizeDelta = pipSize;

                // Posicionar en la esquina configurada
                Vector2 anchorPos = uiConfig.GetPiPAnchorPosition();
                webcamPiPContainer.anchorMin = anchorPos;
                webcamPiPContainer.anchorMax = anchorPos;
                webcamPiPContainer.pivot = anchorPos;

                // Aplicar padding
                Vector2 padding = uiConfig.pipPadding;
                float xOffset = anchorPos.x > 0.5f ? -padding.x : padding.x;
                float yOffset = anchorPos.y > 0.5f ? -padding.y - uiConfig.bottomBarHeight : padding.y + uiConfig.bottomBarHeight;
                webcamPiPContainer.anchoredPosition = new Vector2(xOffset, yOffset);
            }

            // Configurar altura de la barra inferior
            if (bottomControlBar != null)
            {
                bottomControlBar.sizeDelta = new Vector2(bottomControlBar.sizeDelta.x, uiConfig.bottomBarHeight);
            }
        }

        /// <summary>
        /// Animación de entrada de la pantalla de videollamada.
        /// </summary>
        private IEnumerator AnimacionEntrada()
        {
            // Preparar elementos para la animación
            if (mainCanvasGroup != null)
            {
                mainCanvasGroup.alpha = 0f;
            }

            // Esconder controles para slide in
            if (bottomControlBar != null)
            {
                Vector2 originalPos = bottomControlBar.anchoredPosition;
                bottomControlBar.anchoredPosition = new Vector2(originalPos.x, -200f);
            }

            // Esconder PiP para pop in
            if (webcamPiPContainer != null)
            {
                webcamPiPContainer.localScale = Vector3.zero;
            }

            yield return new WaitForSeconds(0.1f);

            // Fade in del canvas principal
            if (mainCanvasGroup != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.FadeIn(mainCanvasGroup, 0.4f);
            }
            else if (mainCanvasGroup != null)
            {
                mainCanvasGroup.alpha = 1f;
            }

            yield return new WaitForSeconds(0.2f);

            // Slide in de la barra de controles
            if (bottomControlBar != null && UITransitionManager.Instance != null)
            {
                Vector2 finalPos = new Vector2(bottomControlBar.anchoredPosition.x, 0f);
                UITransitionManager.Instance.Move(bottomControlBar,
                    bottomControlBar.anchoredPosition, finalPos, 0.4f,
                    UITransitionManager.EaseType.EaseOutCubic);
            }
            else if (bottomControlBar != null)
            {
                bottomControlBar.anchoredPosition = new Vector2(bottomControlBar.anchoredPosition.x, 0f);
            }

            yield return new WaitForSeconds(0.2f);

            // Pop in del PiP
            if (webcamPiPContainer != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.PopIn(webcamPiPContainer, 0.4f);
            }
            else if (webcamPiPContainer != null)
            {
                webcamPiPContainer.localScale = Vector3.one;
            }

            // Marcar animación completada
            _entryAnimationCompleted = true;

            // Activar la animación inicial del conejo
            bunnyController?.PlayGreeting();

            // Iniciar el timer de la videollamada
            IniciarTimer();

            // Iniciar el habla automática del conejo si está habilitada
            if (autoSpeak)
            {
                _coroutineAutoSpeak = StartCoroutine(LoopHablaAutomatica());
            }
        }

        /// <summary>
        /// Configura el botón de micrófono con su listener.
        /// </summary>
        private void ConfigurarBotonMic()
        {
            if (micButton == null) return;

            micButton.onClick.RemoveAllListeners();
            micButton.onClick.AddListener(OnMicButtonPressed);

            // Estado inicial del mic
            ActualizarEstadoMic();

            Debug.Log("[VideoCallUIController] Botón de micrófono configurado.");
        }

        /// <summary>
        /// Configura el botón de jugar con su listener.
        /// </summary>
        private void ConfigurarBotonPlay()
        {
            if (playButton == null) return;

            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(OnPlayButtonPressed);

            Debug.Log("[VideoCallUIController] Botón de jugar configurado.");
        }

        /// <summary>
        /// Callback del botón de micrófono - toggle on/off.
        /// </summary>
        private void OnMicButtonPressed()
        {
            if (!_entryAnimationCompleted || _isHangingUp) return;

            // Animación de presionar
            if (micButton != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.ButtonPress(micButton.transform, 0.9f, 0.1f);
            }

            // Toggle estado
            _micEnabled = !_micEnabled;
            ActualizarEstadoMic();

            Debug.Log($"[VideoCallUIController] Micrófono {(_micEnabled ? "activado" : "desactivado")}.");
        }

        /// <summary>
        /// Actualiza la UI del botón de micrófono según su estado.
        /// </summary>
        private void ActualizarEstadoMic()
        {
            if (micOnIcon != null)
                micOnIcon.gameObject.SetActive(_micEnabled);

            if (micOffIcon != null)
                micOffIcon.gameObject.SetActive(!_micEnabled);

            // Cambiar color del botón según estado
            if (micButtonImage != null && uiConfig != null)
            {
                micButtonImage.color = _micEnabled ? uiConfig.verdePastel : uiConfig.rojoColgar;
            }
        }

        /// <summary>
        /// Callback del botón de jugar - inicia interacción/juego con el conejo.
        /// </summary>
        private void OnPlayButtonPressed()
        {
            if (!_entryAnimationCompleted || _isHangingUp) return;

            // Animación de presionar
            if (playButton != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.ButtonPress(playButton.transform, 0.9f, 0.1f);
            }

            Debug.Log("[VideoCallUIController] Botón de jugar presionado. Iniciando interacción...");

            // Hacer que el conejo reaccione con emoción feliz
            if (bunnyController != null)
            {
                bunnyController.SetEmotion(BunnyEmotion.Happy);
                // Volver a hablar después de un momento
                StartCoroutine(VolverAHablarDespuesDeJugar());
            }
        }

        /// <summary>
        /// Hace que el conejo vuelva a hablar después de la animación de jugar.
        /// </summary>
        private IEnumerator VolverAHablarDespuesDeJugar()
        {
            yield return new WaitForSeconds(2f);

            if (_timerActivo && bunnyController != null)
            {
                bunnyController.StartTalking();
            }
        }

        private void OnDestroy()
        {
            // Desuscribir todos los botones
            if (hangUpButton != null)
                hangUpButton.onClick.RemoveAllListeners();

            if (micButton != null)
                micButton.onClick.RemoveAllListeners();

            if (playButton != null)
                playButton.onClick.RemoveAllListeners();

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
        /// Finaliza la llamada activa con animación, notifica al GameManager
        /// y navega de vuelta a HomeScene.
        /// </summary>
        private void OnBotonColgarPresionado()
        {
            if (_isHangingUp) return;
            _isHangingUp = true;

            Debug.Log("[VideoCallUIController] Botón de colgar presionado.");

            // Deshabilitar todos los botones para evitar interacciones
            if (hangUpButton != null)
                hangUpButton.interactable = false;
            if (micButton != null)
                micButton.interactable = false;
            if (playButton != null)
                playButton.interactable = false;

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

            // Animación de salida y luego navegar
            StartCoroutine(AnimacionSalida());
        }

        /// <summary>
        /// Animación de salida antes de volver a HomeScene.
        /// </summary>
        private IEnumerator AnimacionSalida()
        {
            // Efecto de presionar el botón de colgar
            if (hangUpButton != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.ButtonPress(hangUpButton.transform, 0.85f, 0.15f);
            }

            yield return new WaitForSeconds(0.15f);

            // Pop out del PiP
            if (webcamPiPContainer != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.PopOut(webcamPiPContainer, 0.2f);
            }

            yield return new WaitForSeconds(0.1f);

            // Slide out de la barra de controles
            if (bottomControlBar != null && UITransitionManager.Instance != null)
            {
                Vector2 offscreenPos = new Vector2(bottomControlBar.anchoredPosition.x, -200f);
                UITransitionManager.Instance.Move(bottomControlBar,
                    bottomControlBar.anchoredPosition, offscreenPos, 0.3f,
                    UITransitionManager.EaseType.EaseInCubic);
            }

            yield return new WaitForSeconds(0.2f);

            // Fade out del canvas principal
            if (mainCanvasGroup != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.FadeOut(mainCanvasGroup, 0.3f, onComplete: () =>
                {
                    NavegarAHome();
                });
            }
            else
            {
                NavegarAHome();
            }
        }

        /// <summary>
        /// Navega de vuelta a HomeScene.
        /// </summary>
        private void NavegarAHome()
        {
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
