using UnityEngine;

namespace ConejoPascua.Data
{
    /// <summary>
    /// Enumeración de las emociones disponibles para el conejo.
    /// Cada valor corresponde a un estado de animación y audio distinto.
    /// </summary>
    public enum BunnyEmotion
    {
        /// <summary>Estado de reposo. El conejo está tranquilo y quieto.</summary>
        Idle  = 0,
        /// <summary>Estado de hablar. El conejo mueve la boca y gesticula.</summary>
        Talk  = 1,
        /// <summary>Estado de felicidad. El conejo salta o muestra alegría.</summary>
        Happy = 2,
        /// <summary>Estado de tristeza. El conejo baja las orejas y parece triste.</summary>
        Sad   = 3
    }

    /// <summary>
    /// BunnyConfig - ScriptableObject que centraliza toda la configuración del conejo.
    /// Permite ajustar sonidos, velocidades y colores desde el Inspector de Unity
    /// sin necesidad de modificar código.
    ///
    /// Cómo crear una instancia:
    ///   Assets → Create → ConejoPascua → BunnyConfig
    /// </summary>
    [CreateAssetMenu(
        fileName = "BunnyConfigData",
        menuName  = "ConejoPascua/BunnyConfig",
        order     = 1)]
    public class BunnyConfig : ScriptableObject
    {
        // ─────────────────────────────────────────────
        // Identidad del conejo
        // ─────────────────────────────────────────────

        [Header("Identidad")]
        [Tooltip("Nombre del conejo que se muestra en la UI.")]
        [SerializeField] private string bunnyName = "Conejito Pascua";

        /// <summary>Color principal del conejo. Blanco = sin tinte (color del asset original).</summary>
        [Tooltip("Color principal del conejo. Blanco = sin tinte.")]
        public Color bunnyColor = Color.white;

        // ─────────────────────────────────────────────
        // Clips de audio
        // ─────────────────────────────────────────────

        [Header("Sonidos de Saludo")]
        [Tooltip("Clips de audio que el conejo reproduce al saludar. Se selecciona uno aleatoriamente.")]
        [SerializeField] private AudioClip[] greetingSounds;

        [Header("Sonidos de Felicidad")]
        [Tooltip("Clips de audio para el estado Happy.")]
        [SerializeField] private AudioClip[] happySounds;

        [Header("Sonidos de Tristeza")]
        [Tooltip("Clips de audio para el estado Sad.")]
        [SerializeField] private AudioClip[] sadSounds;

        [Header("Sonidos al Hablar")]
        [Tooltip("Clips de audio para el estado Talk.")]
        [SerializeField] private AudioClip[] talkingSounds;

        // ─────────────────────────────────────────────
        // Configuración de animación
        // ─────────────────────────────────────────────

        [Header("Configuración de Animación")]
        [Tooltip("Velocidad de la animación de hablar. 1.0 = normal.")]
        [Range(0.1f, 3.0f)]
        [SerializeField] private float talkingAnimSpeed = 1.0f;

        [Tooltip("Velocidad de la animación idle.")]
        [Range(0.1f, 2.0f)]
        [SerializeField] private float idleAnimSpeed = 1.0f;

        [Tooltip("Duración de la animación Happy en segundos antes de volver a Idle.")]
        [Range(0.5f, 5.0f)]
        [SerializeField] private float happyAnimDuration = 2.0f;

        [Tooltip("Duración de la animación Sad en segundos antes de volver a Idle.")]
        [Range(0.5f, 5.0f)]
        [SerializeField] private float sadAnimDuration = 2.0f;

        // ─────────────────────────────────────────────
        // Comportamiento de saludo
        // ─────────────────────────────────────────────

        [Header("Comportamiento de Saludo")]
        [Tooltip("Retardo en segundos antes de reproducir el saludo al entrar a VideoCallScene.")]
        [Range(0f, 3f)]
        [SerializeField] private float greetingDelay = 0.5f;

        [Tooltip("Si es true, el conejo repite el saludo periódicamente.")]
        [SerializeField] private bool repeatGreeting = false;

        [Tooltip("Intervalo entre saludos repetidos (segundos). Solo aplica si repeatGreeting = true.")]
        [Range(5f, 60f)]
        [SerializeField] private float greetingRepeatInterval = 15f;

        // ─────────────────────────────────────────────
        // Propiedades de acceso público (PascalCase)
        // ─────────────────────────────────────────────

        /// <summary>Nombre del conejo.</summary>
        public string BunnyName              => bunnyName;

        /// <summary>Clips de audio de saludo.</summary>
        public AudioClip[] GreetingSounds    => greetingSounds;

        /// <summary>Clips de audio para el estado Happy.</summary>
        public AudioClip[] HappySounds       => happySounds;

        /// <summary>Clips de audio para el estado Sad.</summary>
        public AudioClip[] SadSounds         => sadSounds;

        /// <summary>Clips de audio para el estado Talk.</summary>
        public AudioClip[] TalkingSounds     => talkingSounds;

        /// <summary>Velocidad de la animación de hablar.</summary>
        public float TalkingAnimSpeed        => talkingAnimSpeed;

        /// <summary>Velocidad de la animación idle.</summary>
        public float IdleAnimSpeed           => idleAnimSpeed;

        /// <summary>Duración de la animación Happy (segundos).</summary>
        public float HappyAnimDuration       => happyAnimDuration;

        /// <summary>Duración de la animación Sad (segundos).</summary>
        public float SadAnimDuration         => sadAnimDuration;

        /// <summary>Retardo antes del saludo inicial (segundos).</summary>
        public float GreetingDelay           => greetingDelay;

        /// <summary>Si el conejo repite el saludo periódicamente.</summary>
        public bool RepeatGreeting           => repeatGreeting;

        /// <summary>Intervalo entre saludos repetidos (segundos).</summary>
        public float GreetingRepeatInterval  => greetingRepeatInterval;

        // ─────────────────────────────────────────────
        // Métodos utilitarios
        // ─────────────────────────────────────────────

        /// <summary>
        /// Devuelve el arreglo de clips de audio correspondiente a la emoción indicada.
        /// </summary>
        public AudioClip[] GetClipsForEmotion(BunnyEmotion emotion)
        {
            switch (emotion)
            {
                case BunnyEmotion.Idle:  return new AudioClip[0];
                case BunnyEmotion.Talk:  return talkingSounds  ?? new AudioClip[0];
                case BunnyEmotion.Happy: return happySounds    ?? new AudioClip[0];
                case BunnyEmotion.Sad:   return sadSounds      ?? new AudioClip[0];
                default:                 return new AudioClip[0];
            }
        }

        /// <summary>
        /// Devuelve la velocidad de animación correspondiente a la emoción indicada.
        /// </summary>
        public float GetAnimSpeedForEmotion(BunnyEmotion emotion)
        {
            switch (emotion)
            {
                case BunnyEmotion.Idle:  return idleAnimSpeed;
                case BunnyEmotion.Talk:  return talkingAnimSpeed;
                case BunnyEmotion.Happy: return 1.0f;
                case BunnyEmotion.Sad:   return 1.0f;
                default:                 return 1.0f;
            }
        }

        /// <summary>
        /// Valida que la configuración tenga los campos mínimos necesarios.
        /// Retorna true si es válida.
        /// </summary>
        public bool IsValid()
        {
            if (string.IsNullOrEmpty(bunnyName))
            {
                Debug.LogError("[BunnyConfig] El nombre del conejo no puede estar vacío.");
                return false;
            }
            if (talkingAnimSpeed <= 0f)
            {
                Debug.LogError("[BunnyConfig] La velocidad de animación de Talk debe ser > 0.");
                return false;
            }
            return true;
        }

        // ─────────────────────────────────────────────
        // Validación en el Editor
        // (OnValidate se llama al cambiar valores en el Inspector)
        // ─────────────────────────────────────────────

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(bunnyName))
                bunnyName = "Conejito Pascua";

            talkingAnimSpeed = Mathf.Clamp(talkingAnimSpeed, 0.1f, 3.0f);
            idleAnimSpeed    = Mathf.Clamp(idleAnimSpeed,    0.1f, 2.0f);
        }
    }
}
