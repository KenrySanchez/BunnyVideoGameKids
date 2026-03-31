using UnityEngine;

namespace ConejoPascua.Core
{
    /// <summary>
    /// AudioManager - Singleton responsable de todo el audio de la aplicación.
    /// Maneja música de fondo (BGM), efectos de sonido (SFX) y voz del conejo.
    /// Persiste entre escenas con DontDestroyOnLoad.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Singleton
        // ─────────────────────────────────────────────
        private static AudioManager _instance;

        /// <summary>Instancia global del AudioManager.</summary>
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    Debug.LogWarning("[AudioManager] No se encontró instancia en la escena. " +
                                     "Asegúrate de tener un GameObject con AudioManager en la primera escena.");
                }
                return _instance;
            }
        }

        // ─────────────────────────────────────────────
        // AudioSources
        // ─────────────────────────────────────────────

        /// <summary>AudioSource dedicado a la música de fondo.</summary>
        [Header("Fuentes de Audio")]
        [Tooltip("AudioSource para música de fondo (BGM). Se crea automáticamente si es null.")]
        [SerializeField] private AudioSource bgmSource;

        /// <summary>AudioSource dedicado a efectos de sonido cortos.</summary>
        [Tooltip("AudioSource para efectos de sonido (SFX). Se crea automáticamente si es null.")]
        [SerializeField] private AudioSource sfxSource;

        /// <summary>AudioSource dedicado a la voz/speech del conejo.</summary>
        [Tooltip("AudioSource para la voz del conejo. Se crea automáticamente si es null.")]
        [SerializeField] private AudioSource bunnyVoiceSource;

        // ─────────────────────────────────────────────
        // Configuración de volumen
        // ─────────────────────────────────────────────

        [Header("Volumen Inicial")]
        [Range(0f, 1f)]
        [Tooltip("Volumen inicial de la música de fondo.")]
        [SerializeField] private float bgmVolume = 0.5f;

        [Range(0f, 1f)]
        [Tooltip("Volumen inicial de los efectos de sonido.")]
        [SerializeField] private float sfxVolume = 0.8f;

        [Range(0f, 1f)]
        [Tooltip("Volumen inicial de la voz del conejo.")]
        [SerializeField] private float bunnyVoiceVolume = 1.0f;

        // ─────────────────────────────────────────────
        // Propiedades públicas de volumen
        // ─────────────────────────────────────────────

        /// <summary>Volumen de música de fondo (0 a 1).</summary>
        public float BGMVolume
        {
            get => bgmVolume;
            set
            {
                bgmVolume = Mathf.Clamp01(value);
                if (bgmSource != null)
                    bgmSource.volume = bgmVolume;
            }
        }

        /// <summary>Volumen de efectos de sonido (0 a 1).</summary>
        public float SFXVolume
        {
            get => sfxVolume;
            set
            {
                sfxVolume = Mathf.Clamp01(value);
                if (sfxSource != null)
                    sfxSource.volume = sfxVolume;
            }
        }

        /// <summary>Volumen de la voz del conejo (0 a 1).</summary>
        public float BunnyVoiceVolume
        {
            get => bunnyVoiceVolume;
            set
            {
                bunnyVoiceVolume = Mathf.Clamp01(value);
                if (bunnyVoiceSource != null)
                    bunnyVoiceSource.volume = bunnyVoiceVolume;
            }
        }

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Patrón Singleton: destruir duplicados
            if (_instance != null && _instance != this)
            {
                Debug.Log("[AudioManager] Instancia duplicada encontrada. Destruyendo...");
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            InicializarAudioSources();

            Debug.Log("[AudioManager] Inicializado correctamente.");
        }

        // ─────────────────────────────────────────────
        // Inicialización interna
        // ─────────────────────────────────────────────

        /// <summary>
        /// Crea y configura los AudioSources si no fueron asignados en el Inspector.
        /// </summary>
        private void InicializarAudioSources()
        {
            // BGM Source - música en loop
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }
            bgmSource.volume = bgmVolume;

            // SFX Source - efectos cortos, sin loop
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
            sfxSource.volume = sfxVolume;

            // Bunny Voice Source - voz del conejo, sin loop
            if (bunnyVoiceSource == null)
            {
                bunnyVoiceSource = gameObject.AddComponent<AudioSource>();
                bunnyVoiceSource.loop = false;
                bunnyVoiceSource.playOnAwake = false;
            }
            bunnyVoiceSource.volume = bunnyVoiceVolume;
        }

        // ─────────────────────────────────────────────
        // Métodos públicos: BGM
        // ─────────────────────────────────────────────

        /// <summary>
        /// Reproduce un clip de música de fondo en loop.
        /// Si ya hay música sonando, la reemplaza.
        /// </summary>
        /// <param name="clip">El AudioClip a reproducir como BGM.</param>
        public void PlayBGM(AudioClip clip)
        {
            if (clip == null)
            {
                Debug.LogWarning("[AudioManager] PlayBGM: El clip es null.");
                return;
            }

            // Evitar reiniciar el mismo clip si ya está sonando
            if (bgmSource.clip == clip && bgmSource.isPlaying)
                return;

            bgmSource.clip = clip;
            bgmSource.loop = true;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();

            Debug.Log($"[AudioManager] Reproduciendo BGM: {clip.name}");
        }

        /// <summary>
        /// Detiene la música de fondo actual.
        /// </summary>
        public void StopBGM()
        {
            if (bgmSource.isPlaying)
            {
                bgmSource.Stop();
                Debug.Log("[AudioManager] BGM detenida.");
            }
        }

        /// <summary>
        /// Pausa la música de fondo (conserva la posición de reproducción).
        /// </summary>
        public void PauseBGM()
        {
            if (bgmSource.isPlaying)
                bgmSource.Pause();
        }

        /// <summary>
        /// Reanuda la música de fondo desde donde se pausó.
        /// </summary>
        public void ResumeBGM()
        {
            if (!bgmSource.isPlaying && bgmSource.clip != null)
                bgmSource.UnPause();
        }

        // ─────────────────────────────────────────────
        // Métodos públicos: SFX
        // ─────────────────────────────────────────────

        /// <summary>
        /// Reproduce un efecto de sonido una sola vez (one-shot).
        /// Permite superponer múltiples efectos simultáneamente.
        /// </summary>
        /// <param name="clip">El AudioClip del efecto a reproducir.</param>
        public void PlaySFX(AudioClip clip)
        {
            if (clip == null)
            {
                Debug.LogWarning("[AudioManager] PlaySFX: El clip es null.");
                return;
            }

            // PlayOneShot permite superponer sonidos sin interrumpir el anterior
            sfxSource.PlayOneShot(clip, sfxVolume);
            Debug.Log($"[AudioManager] Reproduciendo SFX: {clip.name}");
        }

        /// <summary>
        /// Detiene el efecto de sonido actual.
        /// Nota: No afecta a los clips reproducidos con PlayOneShot.
        /// </summary>
        public void StopSFX()
        {
            sfxSource.Stop();
        }

        // ─────────────────────────────────────────────
        // Métodos públicos: Voz del Conejo
        // ─────────────────────────────────────────────

        /// <summary>
        /// Reproduce un clip de voz del conejo.
        /// Interrumpe cualquier voz anterior que esté sonando.
        /// </summary>
        /// <param name="clip">El AudioClip de voz a reproducir.</param>
        public void PlayBunnySpeech(AudioClip clip)
        {
            if (clip == null)
            {
                Debug.LogWarning("[AudioManager] PlayBunnySpeech: El clip es null.");
                return;
            }

            // Detener voz anterior si está sonando
            if (bunnyVoiceSource.isPlaying)
                bunnyVoiceSource.Stop();

            bunnyVoiceSource.clip = clip;
            bunnyVoiceSource.volume = bunnyVoiceVolume;
            bunnyVoiceSource.Play();

            Debug.Log($"[AudioManager] Reproduciendo voz del conejo: {clip.name}");
        }

        /// <summary>
        /// Detiene la voz del conejo inmediatamente.
        /// </summary>
        public void StopBunnySpeech()
        {
            if (bunnyVoiceSource.isPlaying)
            {
                bunnyVoiceSource.Stop();
                Debug.Log("[AudioManager] Voz del conejo detenida.");
            }
        }

        /// <summary>
        /// Indica si la voz del conejo está sonando actualmente.
        /// </summary>
        public bool IsBunnySpeaking => bunnyVoiceSource != null && bunnyVoiceSource.isPlaying;

        // ─────────────────────────────────────────────
        // Métodos utilitarios
        // ─────────────────────────────────────────────

        /// <summary>
        /// Silencia o restaura todo el audio de la aplicación.
        /// </summary>
        /// <param name="muted">True para silenciar, false para restaurar.</param>
        public void SetMasterMute(bool muted)
        {
            AudioListener.volume = muted ? 0f : 1f;
            Debug.Log($"[AudioManager] Audio {(muted ? "silenciado" : "restaurado")}.");
        }

        /// <summary>
        /// Ajusta el volumen global del AudioListener (afecta todos los sonidos).
        /// </summary>
        /// <param name="volume">Valor entre 0 y 1.</param>
        public void SetMasterVolume(float volume)
        {
            AudioListener.volume = Mathf.Clamp01(volume);
            Debug.Log($"[AudioManager] Volumen master ajustado a: {AudioListener.volume}");
        }

        /// <summary>
        /// Detiene todos los audios activos (BGM, SFX y voz del conejo).
        /// Útil al cambiar de escena o al cerrar la app.
        /// </summary>
        public void StopAllAudio()
        {
            StopBGM();
            StopSFX();
            StopBunnySpeech();
            Debug.Log("[AudioManager] Todo el audio detenido.");
        }
    }
}
