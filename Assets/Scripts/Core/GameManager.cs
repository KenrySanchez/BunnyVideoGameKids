using UnityEngine;
using System;

namespace ConejoPascua.Core
{
    /// <summary>
    /// GameManager: Singleton que mantiene el estado global de la aplicación.
    /// Gestiona el estado de la videollamada y la emoción actual del conejo.
    /// Persiste entre escenas usando DontDestroyOnLoad.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Singleton
        // ─────────────────────────────────────────────

        /// <summary>Instancia única del GameManager.</summary>
        public static GameManager Instance { get; private set; }

        // ─────────────────────────────────────────────
        // Estado global
        // ─────────────────────────────────────────────

        /// <summary>Indica si hay una videollamada activa en este momento.</summary>
        public bool IsCallActive { get; private set; }

        /// <summary>Nombre de la emoción actual del conejo (Idle, Talk, Happy, Sad).</summary>
        public string CurrentBunnyEmotion { get; private set; } = "Idle";

        // ─────────────────────────────────────────────
        // Eventos
        // ─────────────────────────────────────────────

        /// <summary>Se dispara cuando comienza una videollamada.</summary>
        public static event Action OnCallStarted;

        /// <summary>Se dispara cuando termina una videollamada.</summary>
        public static event Action OnCallEnded;

        /// <summary>
        /// Se dispara cuando cambia la emoción del conejo.
        /// Parámetro: nombre de la nueva emoción.
        /// </summary>
        public static event Action<string> OnEmotionChanged;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Patrón Singleton: destruir duplicados y mantener una sola instancia
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[GameManager] Ya existe una instancia. Destruyendo duplicado.");
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // Persistir entre escenas (necesario para mantener estado de llamada)
            DontDestroyOnLoad(gameObject);

            // Inicializar valores por defecto
            IsCallActive = false;
            CurrentBunnyEmotion = "Idle";

            Debug.Log("[GameManager] Inicializado correctamente.");
        }

        private void OnDestroy()
        {
            // Limpiar la referencia singleton cuando se destruye
            if (Instance == this)
            {
                Instance = null;
            }
        }

        // ─────────────────────────────────────────────
        // Métodos públicos: Llamada
        // ─────────────────────────────────────────────

        /// <summary>
        /// Inicia la videollamada con el conejo.
        /// Activa el flag IsCallActive y dispara el evento OnCallStarted.
        /// </summary>
        public void StartCall()
        {
            if (IsCallActive)
            {
                Debug.LogWarning("[GameManager] Se intentó iniciar una llamada que ya está activa.");
                return;
            }

            IsCallActive = true;
            Debug.Log("[GameManager] Videollamada iniciada.");

            // Disparar evento para que los suscriptores reaccionen
            OnCallStarted?.Invoke();

            // Al comenzar la llamada, el conejo saluda
            SetBunnyEmotion("Happy");
        }

        /// <summary>
        /// Finaliza la videollamada activa.
        /// Desactiva el flag IsCallActive y dispara el evento OnCallEnded.
        /// </summary>
        public void EndCall()
        {
            if (!IsCallActive)
            {
                Debug.LogWarning("[GameManager] Se intentó terminar una llamada que no está activa.");
                return;
            }

            IsCallActive = false;
            Debug.Log("[GameManager] Videollamada finalizada.");

            // Volver a emoción idle al colgar
            SetBunnyEmotion("Idle");

            // Disparar evento para que los suscriptores reaccionen
            OnCallEnded?.Invoke();
        }

        // ─────────────────────────────────────────────
        // Métodos públicos: Emoción
        // ─────────────────────────────────────────────

        /// <summary>
        /// Cambia la emoción actual del conejo y notifica a los suscriptores.
        /// </summary>
        /// <param name="emotion">Nombre de la emoción: "Idle", "Talk", "Happy" o "Sad".</param>
        public void SetBunnyEmotion(string emotion)
        {
            if (string.IsNullOrEmpty(emotion))
            {
                Debug.LogError("[GameManager] Se intentó asignar una emoción vacía o nula.");
                return;
            }

            // Evitar disparar el evento si la emoción no cambia
            if (CurrentBunnyEmotion == emotion)
            {
                return;
            }

            string emociónAnterior = CurrentBunnyEmotion;
            CurrentBunnyEmotion = emotion;

            Debug.Log($"[GameManager] Emoción cambiada: {emociónAnterior} → {emotion}");

            // Notificar a BunnyController y demás suscriptores
            OnEmotionChanged?.Invoke(emotion);
        }

        // ─────────────────────────────────────────────
        // Utilidades
        // ─────────────────────────────────────────────

        /// <summary>
        /// Resetea el estado de la app a sus valores iniciales.
        /// Útil para reiniciar la experiencia sin recargar la escena.
        /// </summary>
        public void ResetState()
        {
            if (IsCallActive)
            {
                EndCall();
            }

            SetBunnyEmotion("Idle");
            Debug.Log("[GameManager] Estado de la app reseteado.");
        }
    }
}
