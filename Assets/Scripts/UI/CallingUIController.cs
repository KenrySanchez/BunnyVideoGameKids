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
    /// CallingUIController - Controla la interfaz de la pantalla de "marcando...".
    /// UI estilo Google Meet para niños con animación de ring expandiéndose,
    /// preview del conejo y puntos suspensivos animados.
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

        [Tooltip("Imagen del botón de cancelar.")]
        [SerializeField] private Image cancelButtonImage;

        [Tooltip("Imagen de fondo de la pantalla de llamada.")]
        [SerializeField] private Image backgroundImage;

        [Tooltip("Panel contenedor de los elementos de UI (para animaciones de entrada/salida).")]
        [SerializeField] private GameObject callingPanel;

        [Tooltip("Imagen para la previsualización pequeña del conejo mientras se está llamando.")]
        [SerializeField] private RawImage bunnyPreviewImage;

        [Header("Animación de Ring")]
        [Tooltip("Círculos que se expanden para el efecto de ring/llamando.")]
        [SerializeField] private Image[] ringCircles;

        [Tooltip("Container central para el avatar/preview del conejo.")]
        [SerializeField] private RectTransform avatarContainer;

        [Tooltip("Imagen circular del avatar del conejo.")]
        [SerializeField] private Image bunnyAvatarImage;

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

        /// <summary>Referencia a la coroutine de animación de ring.</summary>
        private Coroutine _coroutineRing;

        /// <summary>Referencia a la coroutine de pulso del avatar.</summary>
        private Coroutine _coroutineAvatarPulse;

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

            // Aplicar estilos de UIConfig
            AplicarEstilosUI();

            // Configurar el botón de cancelar
            ConfigurarBotonCancelar();

            // Mostrar el nombre del conejo si hay configuración disponible
            ConfigurarTextoBienvenida();

            // Iniciar la animación de puntos suspensivos
            IniciarAnimacionPuntos();

            // Iniciar la animación de ring
            IniciarAnimacionRing();

            // Iniciar el contador de auto-avance a VideoCall
            IniciarAutoAvance();

            // Indicar al conejo que entre en animación de "esperando"
            ConfigurarAnimacionConejo();

            // Animación de entrada
            StartCoroutine(AnimacionEntrada());

            Debug.Log("[CallingUIController] Pantalla de llamada iniciada.");
        }

        /// <summary>
        /// Aplica los estilos de UIConfig a los elementos de la UI.
        /// </summary>
        private void AplicarEstilosUI()
        {
            if (uiConfig == null)
            {
                Debug.LogWarning("[CallingUIController] UIConfig no asignado. Usando estilos por defecto.");
                return;
            }

            // Aplicar color al fondo
            if (backgroundImage != null)
            {
                backgroundImage.color = uiConfig.azulFondo;
            }

            // Aplicar color al botón de cancelar
            if (cancelButtonImage != null)
            {
                cancelButtonImage.color = uiConfig.rojoColgar;
            }

            // Aplicar color al texto de llamando
            if (callingStatusText != null)
            {
                callingStatusText.fontSize = uiConfig.tituloFontSize;
                callingStatusText.color = uiConfig.textoOscuro;
            }

            // Aplicar color al nombre del conejo
            if (bunnyNameText != null)
            {
                bunnyNameText.fontSize = uiConfig.subtituloFontSize;
                bunnyNameText.color = uiConfig.verdePastel;
            }

            // Configurar los círculos de ring con el color apropiado
            if (ringCircles != null)
            {
                foreach (var ring in ringCircles)
                {
                    if (ring != null)
                    {
                        ring.color = uiConfig.ringColor;
                    }
                }
            }

            Debug.Log("[CallingUIController] Estilos de UIConfig aplicados.");
        }

        /// <summary>
        /// Animación de entrada de la pantalla de llamada.
        /// </summary>
        private IEnumerator AnimacionEntrada()
        {
            // Preparar elementos para la animación
            if (mainCanvasGroup != null)
            {
                mainCanvasGroup.alpha = 0f;
            }

            if (avatarContainer != null)
            {
                avatarContainer.localScale = Vector3.zero;
            }

            yield return new WaitForSeconds(0.05f);

            // Fade in del canvas
            if (mainCanvasGroup != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.FadeIn(mainCanvasGroup, 0.3f);
            }
            else if (mainCanvasGroup != null)
            {
                mainCanvasGroup.alpha = 1f;
            }

            yield return new WaitForSeconds(0.15f);

            // Pop in del avatar
            if (avatarContainer != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.PopIn(avatarContainer, 0.4f, () =>
                {
                    // Iniciar pulso suave del avatar después del pop in
                    _coroutineAvatarPulse = StartCoroutine(AnimarPulsoAvatar());
                });
            }
            else if (avatarContainer != null)
            {
                avatarContainer.localScale = Vector3.one;
                _coroutineAvatarPulse = StartCoroutine(AnimarPulsoAvatar());
            }
        }

        /// <summary>
        /// Anima un pulso suave en el avatar mientras se llama.
        /// </summary>
        private IEnumerator AnimarPulsoAvatar()
        {
            if (avatarContainer == null) yield break;

            Vector3 escalaBase = Vector3.one;
            float tiempo = 0f;
            float velocidad = 1.5f;
            float intensidad = 0.05f; // Pulso muy suave

            while (_estaActiva)
            {
                tiempo += Time.deltaTime * velocidad;
                float pulso = 1f + intensidad * Mathf.Sin(tiempo * Mathf.PI * 2f);
                avatarContainer.localScale = escalaBase * pulso;
                yield return null;
            }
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
        // Animación de Ring (Círculos expandiéndose)
        // ─────────────────────────────────────────────

        /// <summary>
        /// Inicia la animación de ring con círculos expandiéndose.
        /// </summary>
        private void IniciarAnimacionRing()
        {
            if (ringCircles == null || ringCircles.Length == 0)
            {
                Debug.Log("[CallingUIController] No hay círculos de ring configurados.");
                return;
            }

            if (_coroutineRing != null)
                StopCoroutine(_coroutineRing);

            // Obtener configuración del UIConfig o usar valores por defecto
            float maxScale = uiConfig != null ? uiConfig.ringMaxScale : 2f;
            float duration = uiConfig != null ? uiConfig.ringCycleDuration : 1.2f;
            Color ringColor = uiConfig != null ? uiConfig.ringColor : new Color(0.565f, 0.933f, 0.565f, 0.5f);

            _coroutineRing = StartCoroutine(AnimarRingCircles(maxScale, duration, ringColor));
        }

        /// <summary>
        /// Coroutine que anima los círculos de ring expandiéndose secuencialmente.
        /// </summary>
        private IEnumerator AnimarRingCircles(float maxScale, float cycleDuration, Color ringColor)
        {
            // Calcular delay entre cada círculo
            float delayEntreCirculos = cycleDuration / ringCircles.Length;

            // Inicializar todos los círculos
            foreach (var ring in ringCircles)
            {
                if (ring != null)
                {
                    ring.transform.localScale = Vector3.one;
                    ring.color = ringColor;
                }
            }

            while (_estaActiva)
            {
                // Lanzar cada círculo con delay
                for (int i = 0; i < ringCircles.Length; i++)
                {
                    if (ringCircles[i] != null)
                    {
                        StartCoroutine(AnimarCirculoIndividual(ringCircles[i], maxScale, cycleDuration, ringColor));
                    }
                    yield return new WaitForSeconds(delayEntreCirculos);
                }
            }
        }

        /// <summary>
        /// Anima un círculo individual expandiéndose y desvaneciéndose.
        /// </summary>
        private IEnumerator AnimarCirculoIndividual(Image ring, float maxScale, float duration, Color baseColor)
        {
            if (ring == null) yield break;

            Vector3 escalaInicial = Vector3.one;
            Vector3 escalaFinal = Vector3.one * maxScale;
            Color colorInicial = baseColor;
            Color colorFinal = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);

            ring.transform.localScale = escalaInicial;
            ring.color = colorInicial;

            float tiempo = 0f;

            while (tiempo < duration)
            {
                tiempo += Time.deltaTime;
                float t = tiempo / duration;

                // Ease out para un efecto más natural
                float easedT = 1f - Mathf.Pow(1f - t, 3f); // EaseOutCubic

                ring.transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, easedT);
                ring.color = Color.Lerp(colorInicial, colorFinal, easedT);

                yield return null;
            }

            // Reset para el siguiente ciclo
            ring.transform.localScale = escalaInicial;
            ring.color = colorInicial;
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
        /// Detiene todas las coroutines y regresa a HomeScene con animación.
        /// </summary>
        private void OnCancelButtonPressed()
        {
            if (!_estaActiva)
            {
                Debug.Log("[CallingUIController] Botón cancelar ignorado: la pantalla ya no está activa.");
                return;
            }

            Debug.Log("[CallingUIController] Llamada cancelada por el usuario.");

            // Deshabilitar botón para evitar múltiples pulsaciones
            if (cancelButton != null)
                cancelButton.interactable = false;

            // Marcar como inactiva para detener las coroutines
            _estaActiva = false;
            DetenerTodasLasCoroutines();

            // Animación de salida y luego navegar
            StartCoroutine(AnimacionSalida(() => ProcederAHome()));
        }

        /// <summary>
        /// Animación de salida antes de cambiar de escena.
        /// </summary>
        private IEnumerator AnimacionSalida(System.Action onComplete)
        {
            // Efecto de presionar el botón
            if (cancelButton != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.ButtonPress(cancelButton.transform, 0.9f, 0.1f);
            }

            yield return new WaitForSeconds(0.1f);

            // Fade out del canvas
            if (mainCanvasGroup != null && UITransitionManager.Instance != null)
            {
                UITransitionManager.Instance.FadeOut(mainCanvasGroup, 0.2f, onComplete: () =>
                {
                    onComplete?.Invoke();
                });
            }
            else
            {
                onComplete?.Invoke();
            }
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

            if (_coroutineRing != null)
            {
                StopCoroutine(_coroutineRing);
                _coroutineRing = null;
            }

            if (_coroutineAvatarPulse != null)
            {
                StopCoroutine(_coroutineAvatarPulse);
                _coroutineAvatarPulse = null;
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
