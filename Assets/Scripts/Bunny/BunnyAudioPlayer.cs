using System;
using System.Collections;
using UnityEngine;

namespace ConejoPascua.Bunny
{
    /// <summary>
    /// BunnyAudioPlayer - Componente responsable de reproducir los clips de audio del conejo.
    /// Gestiona la reproducción de clips individuales o aleatorios de un arreglo,
    /// y notifica mediante un evento cuando el audio termina de reproducirse.
    /// </summary>
    public class BunnyAudioPlayer : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Referencias
        // ─────────────────────────────────────────────

        /// <summary>
        /// AudioSource del conejo. Si no se asigna en el Inspector,
        /// se crea automáticamente en Awake.
        /// </summary>
        [Header("Configuración de Audio")]
        [Tooltip("AudioSource utilizado para reproducir los clips del conejo.")]
        [SerializeField] private AudioSource audioSource;

        /// <summary>
        /// Volumen base de reproducción (0 a 1).
        /// </summary>
        [Range(0f, 1f)]
        [Tooltip("Volumen de reproducción del conejo.")]
        [SerializeField] private float volume = 1.0f;

        // ─────────────────────────────────────────────
        // Eventos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Se dispara cuando el clip de audio termina de reproducirse.
        /// Parámetro: el AudioClip que terminó.
        /// </summary>
        public event Action<AudioClip> OnAudioFinished;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Referencia a la coroutine activa de reproducción.</summary>
        private Coroutine _reproduccionActiva;

        /// <summary>Indica si hay un clip reproduciéndose actualmente.</summary>
        public bool IsPlaying => audioSource != null && audioSource.isPlaying;

        /// <summary>El clip que se está reproduciendo actualmente (null si no hay ninguno).</summary>
        public AudioClip ClipActual => audioSource != null ? audioSource.clip : null;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Crear AudioSource automáticamente si no fue asignado en el Inspector
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();

                if (audioSource == null)
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                    Debug.Log("[BunnyAudioPlayer] AudioSource creado automáticamente.");
                }
            }

            // Configurar valores por defecto
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.volume = volume;
        }

        private void OnDestroy()
        {
            // Detener coroutine activa al destruir el componente
            if (_reproduccionActiva != null)
            {
                StopCoroutine(_reproduccionActiva);
                _reproduccionActiva = null;
            }
        }

        // ─────────────────────────────────────────────
        // Métodos públicos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Reproduce un clip de audio específico.
        /// Interrumpe cualquier clip que esté sonando actualmente.
        /// Al finalizar, dispara el evento OnAudioFinished.
        /// </summary>
        /// <param name="clip">El AudioClip a reproducir.</param>
        public void PlayClip(AudioClip clip)
        {
            if (clip == null)
            {
                Debug.LogWarning("[BunnyAudioPlayer] PlayClip: El clip proporcionado es null.");
                return;
            }

            // Detener reproducción previa si existe
            StopAudio();

            // Iniciar nueva reproducción con seguimiento de finalización
            _reproduccionActiva = StartCoroutine(ReproducirConCallback(clip));
        }

        /// <summary>
        /// Selecciona y reproduce un clip aleatorio del arreglo proporcionado.
        /// Si el arreglo está vacío o es null, no hace nada.
        /// </summary>
        /// <param name="clips">Arreglo de AudioClips del cual seleccionar aleatoriamente.</param>
        public void PlayRandomClip(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
            {
                Debug.LogWarning("[BunnyAudioPlayer] PlayRandomClip: El arreglo de clips está vacío o es null.");
                return;
            }

            // Filtrar clips nulos del arreglo
            System.Collections.Generic.List<AudioClip> clipsValidos =
                new System.Collections.Generic.List<AudioClip>();

            foreach (AudioClip clip in clips)
            {
                if (clip != null)
                    clipsValidos.Add(clip);
            }

            if (clipsValidos.Count == 0)
            {
                Debug.LogWarning("[BunnyAudioPlayer] PlayRandomClip: Todos los clips del arreglo son null.");
                return;
            }

            // Seleccionar índice aleatorio y reproducir
            int indiceAleatorio = UnityEngine.Random.Range(0, clipsValidos.Count);
            AudioClip clipSeleccionado = clipsValidos[indiceAleatorio];

            Debug.Log($"[BunnyAudioPlayer] Reproduciendo clip aleatorio: {clipSeleccionado.name} " +
                      $"(índice {indiceAleatorio} de {clipsValidos.Count})");

            PlayClip(clipSeleccionado);
        }

        /// <summary>
        /// Detiene inmediatamente el audio que se está reproduciendo.
        /// También cancela la coroutine de seguimiento activa.
        /// </summary>
        public void StopAudio()
        {
            // Cancelar coroutine de seguimiento si está activa
            if (_reproduccionActiva != null)
            {
                StopCoroutine(_reproduccionActiva);
                _reproduccionActiva = null;
            }

            // Detener el AudioSource
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
                Debug.Log("[BunnyAudioPlayer] Audio detenido.");
            }
        }

        /// <summary>
        /// Pausa el audio actual (conserva la posición de reproducción).
        /// </summary>
        public void PauseAudio()
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Pause();
                Debug.Log("[BunnyAudioPlayer] Audio pausado.");
            }
        }

        /// <summary>
        /// Reanuda el audio pausado desde donde se detuvo.
        /// </summary>
        public void ResumeAudio()
        {
            if (audioSource != null && !audioSource.isPlaying && audioSource.clip != null)
            {
                audioSource.UnPause();
                Debug.Log("[BunnyAudioPlayer] Audio reanudado.");
            }
        }

        /// <summary>
        /// Ajusta el volumen del AudioSource en tiempo real.
        /// </summary>
        /// <param name="nuevoVolumen">Valor entre 0 y 1.</param>
        public void SetVolume(float nuevoVolumen)
        {
            volume = Mathf.Clamp01(nuevoVolumen);
            if (audioSource != null)
                audioSource.volume = volume;
        }

        // ─────────────────────────────────────────────
        // Coroutine de reproducción con callback
        // ─────────────────────────────────────────────

        /// <summary>
        /// Coroutine que reproduce un clip y espera a que termine
        /// para disparar el evento OnAudioFinished.
        /// </summary>
        /// <param name="clip">El clip a reproducir.</param>
        private IEnumerator ReproducirConCallback(AudioClip clip)
        {
            // Configurar y reproducir el clip
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.Play();

            Debug.Log($"[BunnyAudioPlayer] Reproduciendo: {clip.name} " +
                      $"(duración: {clip.length:F2}s)");

            // Esperar a que el AudioSource termine de reproducir
            // Usamos el tiempo del clip como referencia más confiable que isPlaying
            float tiempoEspera = clip.length + 0.05f; // pequeño margen de seguridad
            float tiempoTranscurrido = 0f;

            while (tiempoTranscurrido < tiempoEspera && audioSource.isPlaying)
            {
                tiempoTranscurrido += Time.deltaTime;
                yield return null;
            }

            _reproduccionActiva = null;

            Debug.Log($"[BunnyAudioPlayer] Clip finalizado: {clip.name}");

            // Notificar a los suscriptores que el audio terminó
            OnAudioFinished?.Invoke(clip);
        }
    }
}
