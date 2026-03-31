using UnityEngine;

namespace ConejoPascua.Bunny
{
    /// <summary>
    /// BunnyAnimator - Wrapper del componente Animator de Unity para el conejo.
    /// Expone métodos semánticos para cada estado de animación y provee
    /// un stub listo para integrar Rive cuando se agreguen los assets .riv.
    /// </summary>
    public class BunnyAnimator : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Constantes: nombres de triggers en el Animator Controller
        // ─────────────────────────────────────────────

        /// <summary>Trigger para la animación de reposo (idle).</summary>
        public const string TRIGGER_IDLE  = "Idle";

        /// <summary>Trigger para la animación de hablar (talk).</summary>
        public const string TRIGGER_TALK  = "Talk";

        /// <summary>Trigger para la animación de felicidad (happy).</summary>
        public const string TRIGGER_HAPPY = "Happy";

        /// <summary>Trigger para la animación de tristeza (sad).</summary>
        public const string TRIGGER_SAD   = "Sad";

        /// <summary>Parámetro float que controla la velocidad general de animación.</summary>
        private const string PARAM_ANIM_SPEED = "AnimSpeed";

        // ─────────────────────────────────────────────
        // Referencias
        // ─────────────────────────────────────────────

        [Header("Componentes")]
        [Tooltip("Componente Animator de Unity asignado al conejo. " +
                 "Si es null se intentará obtener del mismo GameObject.")]
        [SerializeField] private Animator animator;

        // ─────────────────────────────────────────────
        // Estado interno
        // ─────────────────────────────────────────────

        /// <summary>Animación actualmente activa (para evitar re-triggers innecesarios).</summary>
        private string _currentAnimation = "";

        /// <summary>Indica si se está usando Rive en lugar del Animator estándar.</summary>
        private bool _usingRive = false;

        // ─────────────────────────────────────────────
        // Unity Lifecycle
        // ─────────────────────────────────────────────

        private void Awake()
        {
            // Intentar obtener el Animator del mismo GameObject si no fue asignado
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (animator == null)
            {
                Debug.LogWarning("[BunnyAnimator] No se encontró un componente Animator. " +
                                 "Las animaciones estándar no funcionarán. " +
                                 "Asegúrate de asignar uno en el Inspector o usar Rive.");
            }
            else
            {
                Debug.Log("[BunnyAnimator] Animator inicializado correctamente.");
            }
        }

        // ─────────────────────────────────────────────
        // Métodos públicos: Animaciones estándar (Unity Animator)
        // ─────────────────────────────────────────────

        /// <summary>
        /// Activa la animación de reposo (Idle).
        /// El conejo estará quieto, respirando suavemente.
        /// </summary>
        public void PlayIdle()
        {
            ActivarTrigger(TRIGGER_IDLE);
        }

        /// <summary>
        /// Activa la animación de hablar (Talk).
        /// El conejo mueve la boca y hace gestos al hablar.
        /// </summary>
        public void PlayTalk()
        {
            ActivarTrigger(TRIGGER_TALK);
        }

        /// <summary>
        /// Activa la animación de felicidad (Happy).
        /// El conejo salta, sonríe o hace gestos alegres.
        /// </summary>
        public void PlayHappy()
        {
            ActivarTrigger(TRIGGER_HAPPY);
        }

        /// <summary>
        /// Activa la animación de tristeza (Sad).
        /// El conejo baja las orejas y hace gestos tristes.
        /// </summary>
        public void PlaySad()
        {
            ActivarTrigger(TRIGGER_SAD);
        }

        /// <summary>
        /// Ajusta la velocidad global de reproducción de las animaciones.
        /// Útil para sincronizar la animación de hablar con el audio.
        /// </summary>
        /// <param name="speed">
        /// Velocidad de animación. 1.0 = normal, 0.5 = mitad de velocidad, 2.0 = doble velocidad.
        /// </param>
        public void SetAnimationSpeed(float speed)
        {
            if (animator == null) return;

            // Asegurarse de que la velocidad sea positiva
            float velocidadSegura = Mathf.Max(0f, speed);

            // Intentar setear el parámetro float si existe en el controller
            if (TieneParametro(PARAM_ANIM_SPEED))
            {
                animator.SetFloat(PARAM_ANIM_SPEED, velocidadSegura);
            }
            else
            {
                // Si no existe el parámetro, ajustar la velocidad global del Animator
                animator.speed = velocidadSegura;
            }

            Debug.Log($"[BunnyAnimator] Velocidad de animación ajustada a: {velocidadSegura}");
        }

        /// <summary>
        /// Devuelve el nombre de la animación actualmente activa.
        /// </summary>
        public string GetCurrentAnimation()
        {
            return _currentAnimation;
        }

        /// <summary>
        /// Pausa todas las animaciones (velocidad = 0).
        /// </summary>
        public void PauseAnimation()
        {
            SetAnimationSpeed(0f);
        }

        /// <summary>
        /// Reanuda las animaciones a velocidad normal (velocidad = 1).
        /// </summary>
        public void ResumeAnimation()
        {
            SetAnimationSpeed(1f);
        }

        // ─────────────────────────────────────────────
        // Stub: Integración con Rive
        // ─────────────────────────────────────────────

        /// <summary>
        /// [STUB - FASE 2] Reproduce una animación de Rive por nombre de estado.
        ///
        /// Para implementar:
        /// 1. Importar el paquete rive-unity desde el manifest.json.
        /// 2. Agregar el archivo .riv en Assets/RiveAnimations/Bunny/.
        /// 3. Reemplazar este stub con la API real de Rive:
        ///    - Obtener referencia a RiveStateMachine
        ///    - Llamar a riveStateMachine.SetInput("state", stateName)
        ///    o bien usar el Artboard/File directamente.
        ///
        /// Ejemplo de implementación futura:
        /// <code>
        ///   // using Rive;
        ///   // _riveStateMachine.SetInput("BunnyState", stateName);
        /// </code>
        /// </summary>
        /// <param name="stateName">
        /// Nombre del estado en la máquina de estados de Rive.
        /// Valores esperados: "idle", "talk", "happy", "sad".
        /// </param>
        public void PlayRiveAnimation(string stateName)
        {
            // ── IMPLEMENTACIÓN PENDIENTE ──────────────────────────────────────
            // Este método es un stub preparatorio para la integración con Rive.
            // Cuando se agreguen los assets .riv, reemplaza este cuerpo con la
            // llamada correspondiente a la API de rive-unity.
            // ─────────────────────────────────────────────────────────────────

            Debug.Log($"[BunnyAnimator] [STUB Rive] Solicitada animación Rive: '{stateName}'. " +
                      "Integración Rive pendiente. Ver Assets/RiveAnimations/README.md");

            // Mientras no esté implementado, hacer fallback al Animator estándar
            switch (stateName.ToLowerInvariant())
            {
                case "idle":
                    PlayIdle();
                    break;
                case "talk":
                    PlayTalk();
                    break;
                case "happy":
                    PlayHappy();
                    break;
                case "sad":
                    PlaySad();
                    break;
                default:
                    Debug.LogWarning($"[BunnyAnimator] Estado Rive desconocido: '{stateName}'. " +
                                     "Usando Idle como fallback.");
                    PlayIdle();
                    break;
            }
        }

        /// <summary>
        /// [STUB - FASE 2] Activa o desactiva el modo Rive.
        /// Cuando está activo, las llamadas de animación usan la API de Rive
        /// en lugar del Animator estándar de Unity.
        /// </summary>
        /// <param name="useRive">True para usar Rive, false para usar Animator estándar.</param>
        public void SetRiveMode(bool useRive)
        {
            _usingRive = useRive;
            Debug.Log($"[BunnyAnimator] Modo Rive: {(_usingRive ? "ACTIVO" : "INACTIVO")}");
        }

        // ─────────────────────────────────────────────
        // Métodos privados de utilidad
        // ─────────────────────────────────────────────

        /// <summary>
        /// Activa un trigger en el Animator, evitando re-triggers del mismo estado.
        /// Si el modo Rive está activo, delega a PlayRiveAnimation.
        /// </summary>
        /// <param name="triggerName">Nombre del trigger a activar.</param>
        private void ActivarTrigger(string triggerName)
        {
            // Si está en modo Rive, delegar
            if (_usingRive)
            {
                PlayRiveAnimation(triggerName.ToLowerInvariant());
                return;
            }

            // Evitar re-trigger innecesario si ya está en esa animación
            if (_currentAnimation == triggerName)
            {
                return;
            }

            if (animator == null)
            {
                Debug.LogWarning($"[BunnyAnimator] Animator no disponible. No se puede activar: {triggerName}");
                return;
            }

            // Verificar que el trigger existe en el controller
            if (!TieneParametro(triggerName))
            {
                Debug.LogWarning($"[BunnyAnimator] El Animator no tiene el trigger '{triggerName}'. " +
                                 "Verifica el Animator Controller del conejo.");
                return;
            }

            // Resetear el trigger anterior para evitar conflictos
            if (!string.IsNullOrEmpty(_currentAnimation))
            {
                animator.ResetTrigger(_currentAnimation);
            }

            // Activar el nuevo trigger
            animator.SetTrigger(triggerName);
            _currentAnimation = triggerName;

            Debug.Log($"[BunnyAnimator] Animación activada: {triggerName}");
        }

        /// <summary>
        /// Verifica si el Animator Controller tiene un parámetro con el nombre dado.
        /// Evita excepciones al intentar setear parámetros inexistentes.
        /// </summary>
        /// <param name="paramName">Nombre del parámetro a buscar.</param>
        /// <returns>True si el parámetro existe en el Animator Controller.</returns>
        private bool TieneParametro(string paramName)
        {
            if (animator == null || animator.runtimeAnimatorController == null)
                return false;

            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == paramName)
                    return true;
            }
            return false;
        }
    }
}
