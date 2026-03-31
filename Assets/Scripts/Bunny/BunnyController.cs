using System.Collections;
using UnityEngine;
using ConejoPascua.Core;
using ConejoPascua.Data;

namespace ConejoPascua.Bunny
{
    /// <summary>
    /// BunnyController - Controlador principal del conejo de Pascua.
    /// Orquesta las animaciones y el audio del conejo según el estado emocional.
    /// Se suscribe al evento OnEmotionChanged del GameManager para reaccionar
    /// automáticamente a los cambios de emoción globales.
    /// </summary>
    public class BunnyController : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Referencias a componentes
        // ─────────────────────────────────────────────

        [Header("Componentes del Conejo")]
        [Tooltip("Componente que gestiona las animaciones del conejo.")]
        [SerializeField] private BunnyAnimator bunnyAnimator;

        [Tooltip("Componente que gestiona la reproducción de audio del conejo.")]
        [SerializeField] private BunnyAudioPlayer audioPlayer;

        [Tooltip("Configuración de datos del conejo (ScriptableObject).")]
        [SerializeField] private BunnyConfig config;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Emoción actual del conejo.</summary>
        private BunnyEmotion _emociónActual = BunnyEmotion.Idle;

        /// <summary>Indica si el conejo está actualmente hablando.</summary>
        private bool _estáHablando = false;

        /// <summary>Referencia a la coroutine de secuencia de saludo.</summary>
        private Coroutine _coroutineSaludo;

        /// <summary>Referencia a la coroutine de hablar en loop.</summary>
        private Coroutine _coroutineHablando;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Intentar obtener referencias automáticamente si no fueron asignadas
            if (bunnyAnimator == null)
                bunnyAnimator = GetComponent<BunnyAnimator>();

            if (audioPlayer == null)
                audioPlayer = GetComponent<BunnyAudioPlayer>();

            if (bunnyAnimator == null)
                Debug.LogWarning("[BunnyController] BunnyAnimator no encontrado. Las animaciones no funcionarán.");

            if (audioPlayer == null)
                Debug.LogWarning("[BunnyController] BunnyAudioPlayer no encontrado. El audio no funcionará.");

            if (config == null)
                Debug.LogWarning("[BunnyController] BunnyConfig no asignado. Usando valores por defecto.");
        }

        private void Start()
        {
            // Comenzar en estado Idle al iniciar la escena
            SetEmotion(BunnyEmotion.Idle);

            Debug.Log("[BunnyController] Conejo inicializado en estado Idle.");
        }

        private void OnEnable()
        {
            // Suscribirse al evento de cambio de emoción del GameManager
            GameManager.OnEmotionChanged += ManejarCambioEmocion;
            GameManager.OnCallStarted    += ManejarLlamadaIniciada;
            GameManager.OnCallEnded      += ManejarLlamadaTerminada;

            Debug.Log("[BunnyController] Suscrito a eventos del GameManager.");
        }

        private void OnDisable()
        {
            // Desuscribirse de los eventos al desactivar para evitar memory leaks
            GameManager.OnEmotionChanged -= ManejarCambioEmocion;
            GameManager.OnCallStarted    -= ManejarLlamadaIniciada;
            GameManager.OnCallEnded      -= ManejarLlamadaTerminada;

            Debug.Log("[BunnyController] Desuscrito de eventos del GameManager.");
        }

        private void OnDestroy()
        {
            // Limpiar coroutines activas al destruir
            DetenerTodasLasCoroutines();
        }

        // ─────────────────────────────────────────────
        // Métodos públicos: Control de emociones
        // ─────────────────────────────────────────────

        /// <summary>
        /// Establece la emoción del conejo y activa la animación y audio correspondientes.
        /// </summary>
        /// <param name="emocion">La emoción a establecer.</param>
        public void SetEmotion(BunnyEmotion emocion)
        {
            if (_emociónActual == emocion) return;

            _emociónActual = emocion;
            Debug.Log($"[BunnyController] Emoción cambiada a: {emocion}");

            // Detener cualquier coroutine activa antes de cambiar emoción
            DetenerTodasLasCoroutines();

            // Activar la animación correspondiente
            switch (emocion)
            {
                case BunnyEmotion.Idle:
                    bunnyAnimator?.PlayIdle();
                    break;

                case BunnyEmotion.Talk:
                    bunnyAnimator?.PlayTalk();
                    break;

                case BunnyEmotion.Happy:
                    bunnyAnimator?.PlayHappy();
                    break;

                case BunnyEmotion.Sad:
                    bunnyAnimator?.PlaySad();
                    break;

                default:
                    bunnyAnimator?.PlayIdle();
                    break;
            }
        }

        /// <summary>
        /// Reproduce la secuencia de saludo del conejo:
        /// Animación Happy + clip de saludo aleatorio → vuelve a Idle al terminar.
        /// </summary>
        public void PlayGreeting()
        {
            // Cancelar saludo previo si existía
            if (_coroutineSaludo != null)
            {
                StopCoroutine(_coroutineSaludo);
                _coroutineSaludo = null;
            }

            _coroutineSaludo = StartCoroutine(SecuenciaSaludo());
        }

        /// <summary>
        /// Inicia la animación y el audio de hablar en loop.
        /// El conejo continuará hablando hasta que se llame a StopTalking().
        /// </summary>
        public void StartTalking()
        {
            if (_estáHablando)
            {
                Debug.Log("[BunnyController] El conejo ya estaba hablando.");
                return;
            }

            _estáHablando = true;
            SetEmotion(BunnyEmotion.Talk);

            // Iniciar coroutine de reproducción de audio en loop
            if (_coroutineHablando != null)
                StopCoroutine(_coroutineHablando);

            _coroutineHablando = StartCoroutine(LoopDeHabla());

            Debug.Log("[BunnyController] El conejo comenzó a hablar.");
        }

        /// <summary>
        /// Detiene la animación y el audio de hablar.
        /// El conejo vuelve al estado Idle.
        /// </summary>
        public void StopTalking()
        {
            if (!_estáHablando) return;

            _estáHablando = false;

            // Detener coroutine de habla
            if (_coroutineHablando != null)
            {
                StopCoroutine(_coroutineHablando);
                _coroutineHablando = null;
            }

            // Detener audio y volver a Idle
            audioPlayer?.StopAudio();
            SetEmotion(BunnyEmotion.Idle);

            Debug.Log("[BunnyController] El conejo dejó de hablar.");
        }

        /// <summary>
        /// Activa la animación y audio de felicidad.
        /// Regresa a Idle automáticamente al terminar el clip.
        /// </summary>
        public void PlayHappy()
        {
            SetEmotion(BunnyEmotion.Happy);

            // Reproducir sonido de felicidad aleatorio si hay clips configurados
            if (config != null && config.HappySounds != null && config.HappySounds.Length > 0)
            {
                audioPlayer?.PlayRandomClip(config.HappySounds);
            }

            // Volver a Idle tras la animación happy
            StartCoroutine(VolverAIdleTras(2.5f));
        }

        /// <summary>
        /// Activa la animación y audio de tristeza.
        /// Regresa a Idle automáticamente al terminar el clip.
        /// </summary>
        public void PlaySad()
        {
            SetEmotion(BunnyEmotion.Sad);

            // Reproducir sonido de tristeza aleatorio si hay clips configurados
            if (config != null && config.SadSounds != null && config.SadSounds.Length > 0)
            {
                audioPlayer?.PlayRandomClip(config.SadSounds);
            }

            // Volver a Idle tras la animación sad
            StartCoroutine(VolverAIdleTras(3.0f));
        }

        // ─────────────────────────────────────────────
        // Métodos privados: Manejadores de eventos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Responde al evento GameManager.OnEmotionChanged.
        /// Traduce el string de emoción al enum BunnyEmotion.
        /// </summary>
        /// <param name="nombreEmocion">Nombre de la nueva emoción.</param>
        private void ManejarCambioEmocion(string nombreEmocion)
        {
            BunnyEmotion emocion = TraducirEmocion(nombreEmocion);
            SetEmotion(emocion);
        }

        /// <summary>
        /// Responde al evento GameManager.OnCallStarted.
        /// El conejo reacciona alegremente al inicio de la llamada.
        /// </summary>
        private void ManejarLlamadaIniciada()
        {
            Debug.Log("[BunnyController] Llamada iniciada: el conejo saluda.");
            PlayGreeting();
        }

        /// <summary>
        /// Responde al evento GameManager.OnCallEnded.
        /// El conejo se despide y vuelve a Idle.
        /// </summary>
        private void ManejarLlamadaTerminada()
        {
            Debug.Log("[BunnyController] Llamada terminada: el conejo se despide.");
            StopTalking();
            SetEmotion(BunnyEmotion.Idle);
        }

        // ─────────────────────────────────────────────
        // Coroutines
        // ─────────────────────────────────────────────

        /// <summary>
        /// Coroutine que ejecuta la secuencia completa de saludo:
        /// 1. Animación Happy
        /// 2. Clip de saludo aleatorio
        /// 3. Espera a que termine el audio
        /// 4. Regresa a Idle
        /// </summary>
        private IEnumerator SecuenciaSaludo()
        {
            Debug.Log("[BunnyController] Iniciando secuencia de saludo...");

            // 1. Activar animación Happy durante el saludo
            bunnyAnimator?.PlayHappy();
            _emociónActual = BunnyEmotion.Happy;

            // 2. Reproducir sonido de saludo aleatorio
            bool hayClipDeSaludo = config != null
                                   && config.GreetingSounds != null
                                   && config.GreetingSounds.Length > 0;

            if (hayClipDeSaludo)
            {
                audioPlayer?.PlayRandomClip(config.GreetingSounds);

                // 3. Esperar a que termine el audio de saludo
                if (audioPlayer != null)
                {
                    // Esperar mientras el audio esté reproduciéndose
                    float tiempoMaxEspera = 5f; // evitar loop infinito
                    float tiempoTranscurrido = 0f;

                    // Pequeña pausa para que el AudioSource empiece a reproducir
                    yield return new WaitForSeconds(0.1f);

                    while (audioPlayer.IsPlaying && tiempoTranscurrido < tiempoMaxEspera)
                    {
                        tiempoTranscurrido += Time.deltaTime;
                        yield return null;
                    }
                }
            }
            else
            {
                // Si no hay clips, esperar un tiempo fijo para la animación
                yield return new WaitForSeconds(2.0f);
            }

            // 4. Regresar a estado Idle al terminar el saludo
            _emociónActual = BunnyEmotion.Idle; // reset para permitir la transición
            SetEmotion(BunnyEmotion.Idle);

            _coroutineSaludo = null;
            Debug.Log("[BunnyController] Secuencia de saludo completada.");
        }

        /// <summary>
        /// Coroutine que reproduce clips de habla en loop mientras _estáHablando sea true.
        /// Usa los talkingSounds del BunnyConfig.
        /// </summary>
        private IEnumerator LoopDeHabla()
        {
            while (_estáHablando)
            {
                bool hayClipsDeTalk = config != null
                                      && config.TalkingSounds != null
                                      && config.TalkingSounds.Length > 0;

                if (hayClipsDeTalk)
                {
                    audioPlayer?.PlayRandomClip(config.TalkingSounds);

                    // Esperar a que termine el clip antes de reproducir el siguiente
                    float tiempoMaxEspera = 5f;
                    float tiempoTranscurrido = 0f;

                    yield return new WaitForSeconds(0.15f); // margen de inicio

                    while (audioPlayer != null && audioPlayer.IsPlaying
                           && tiempoTranscurrido < tiempoMaxEspera)
                    {
                        tiempoTranscurrido += Time.deltaTime;
                        yield return null;
                    }

                    // Pequeña pausa entre frases para mayor naturalidad
                    yield return new WaitForSeconds(0.3f);
                }
                else
                {
                    // Sin clips: solo mantener la animación Talk activa
                    yield return new WaitForSeconds(1f);
                }
            }

            _coroutineHablando = null;
        }

        /// <summary>
        /// Coroutine que espera un tiempo determinado y luego vuelve el conejo a Idle.
        /// Usada después de animaciones de Happy y Sad.
        /// </summary>
        /// <param name="segundos">Segundos a esperar antes de volver a Idle.</param>
        private IEnumerator VolverAIdleTras(float segundos)
        {
            yield return new WaitForSeconds(segundos);

            // Solo volver a Idle si no hubo otro cambio de emoción en el ínterin
            if (_emociónActual == BunnyEmotion.Happy || _emociónActual == BunnyEmotion.Sad)
            {
                _emociónActual = BunnyEmotion.Idle; // reset para permitir transición
                SetEmotion(BunnyEmotion.Idle);
            }
        }

        // ─────────────────────────────────────────────
        // Utilidades privadas
        // ─────────────────────────────────────────────

        /// <summary>
        /// Convierte un string de emoción al enum BunnyEmotion correspondiente.
        /// No distingue mayúsculas/minúsculas.
        /// </summary>
        /// <param name="nombreEmocion">Nombre en texto de la emoción.</param>
        /// <returns>El enum BunnyEmotion correspondiente, o Idle si no se reconoce.</returns>
        private BunnyEmotion TraducirEmocion(string nombreEmocion)
        {
            if (string.IsNullOrEmpty(nombreEmocion))
                return BunnyEmotion.Idle;

            switch (nombreEmocion.ToLowerInvariant())
            {
                case "idle":  return BunnyEmotion.Idle;
                case "talk":  return BunnyEmotion.Talk;
                case "happy": return BunnyEmotion.Happy;
                case "sad":   return BunnyEmotion.Sad;
                default:
                    Debug.LogWarning($"[BunnyController] Emoción desconocida: '{nombreEmocion}'. Usando Idle.");
                    return BunnyEmotion.Idle;
            }
        }

        /// <summary>
        /// Cancela todas las coroutines activas del controlador.
        /// Llamar antes de cambiar estados abruptamente.
        /// </summary>
        private void DetenerTodasLasCoroutines()
        {
            if (_coroutineSaludo != null)
            {
                StopCoroutine(_coroutineSaludo);
                _coroutineSaludo = null;
            }

            if (_coroutineHablando != null)
            {
                StopCoroutine(_coroutineHablando);
                _coroutineHablando = null;
            }

            _estáHablando = false;
        }
    }
}
