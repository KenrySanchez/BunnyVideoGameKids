using UnityEngine;

namespace ConejoPascua.Data
{
    /// <summary>
    /// UIConfig - Configuración de estilos de UI para niños estilo Google Meet.
    /// Define colores pasteles, tamaños de botones gigantes, y configuraciones
    /// responsive para Fire HD 8 (1280x800).
    /// </summary>
    [CreateAssetMenu(fileName = "UIConfigData", menuName = "ConejoPascua/UI Config", order = 2)]
    public class UIConfig : ScriptableObject
    {
        // ─────────────────────────────────────────────
        // Paleta de Colores Pasteles para Niños
        // ─────────────────────────────────────────────

        [Header("Paleta de Colores Principal")]
        [Tooltip("Rosa pastel principal - botones primarios (#FFB6C1)")]
        public Color rosaPastel = new Color(1f, 0.714f, 0.757f, 1f); // #FFB6C1

        [Tooltip("Verde pastel - botones secundarios y éxito (#90EE90)")]
        public Color verdePastel = new Color(0.565f, 0.933f, 0.565f, 1f); // #90EE90

        [Tooltip("Dorado - acentos y elementos especiales (#FFD700)")]
        public Color dorado = new Color(1f, 0.843f, 0f, 1f); // #FFD700

        [Header("Colores de UI")]
        [Tooltip("Rojo para botón de colgar (#FF6B6B)")]
        public Color rojoColgar = new Color(1f, 0.420f, 0.420f, 1f); // #FF6B6B

        [Tooltip("Azul claro para fondos (#E8F4FD)")]
        public Color azulFondo = new Color(0.910f, 0.957f, 0.992f, 1f); // #E8F4FD

        [Tooltip("Blanco cremoso para textos sobre fondos oscuros (#FFFEF5)")]
        public Color blancoCremoso = new Color(1f, 0.996f, 0.961f, 1f); // #FFFEF5

        [Tooltip("Púrpura pastel para elementos de juego (#DDA0DD)")]
        public Color purpuraPastel = new Color(0.867f, 0.627f, 0.867f, 1f); // #DDA0DD

        [Tooltip("Color de texto principal (#333333)")]
        public Color textoOscuro = new Color(0.2f, 0.2f, 0.2f, 1f); // #333333

        [Tooltip("Color de sombra de botones")]
        public Color sombraBoton = new Color(0f, 0f, 0f, 0.15f);

        // ─────────────────────────────────────────────
        // Tamaños de Botones Gigantes (Kids-Friendly)
        // ─────────────────────────────────────────────

        [Header("Tamaños de Botones (píxeles)")]
        [Tooltip("Tamaño del botón principal de llamar (gigante)")]
        public Vector2 botonLlamarSize = new Vector2(400f, 120f);

        [Tooltip("Tamaño del botón de colgar (grande, rojo)")]
        public Vector2 botonColgarSize = new Vector2(180f, 80f);

        [Tooltip("Tamaño de botones de control (mic, jugar)")]
        public Vector2 botonControlSize = new Vector2(100f, 100f);

        [Tooltip("Tamaño del botón de settings (pequeño)")]
        public Vector2 botonSettingsSize = new Vector2(60f, 60f);

        [Tooltip("Tamaño del botón de cancelar")]
        public Vector2 botonCancelarSize = new Vector2(200f, 70f);

        [Tooltip("Radio de esquinas redondeadas para botones")]
        [Range(10f, 50f)]
        public float borderRadius = 25f;

        // ─────────────────────────────────────────────
        // Configuración de Texto
        // ─────────────────────────────────────────────

        [Header("Tamaños de Fuente")]
        [Tooltip("Tamaño de fuente para títulos principales")]
        [Range(36f, 72f)]
        public float tituloFontSize = 48f;

        [Tooltip("Tamaño de fuente para texto de botones")]
        [Range(24f, 48f)]
        public float botonFontSize = 36f;

        [Tooltip("Tamaño de fuente para texto secundario")]
        [Range(18f, 32f)]
        public float subtituloFontSize = 24f;

        [Tooltip("Tamaño de fuente para timer")]
        [Range(28f, 48f)]
        public float timerFontSize = 36f;

        // ─────────────────────────────────────────────
        // Configuración de Layout VideoCall
        // ─────────────────────────────────────────────

        [Header("Layout VideoCall (porcentajes)")]
        [Tooltip("Porcentaje de pantalla para el Bunny (0-1)")]
        [Range(0.5f, 0.85f)]
        public float bunnyAreaPercent = 0.70f;

        [Tooltip("Porcentaje de pantalla para PiP webcam (0-1)")]
        [Range(0.15f, 0.35f)]
        public float webcamPiPPercent = 0.25f;

        [Tooltip("Altura de la barra de controles inferior")]
        [Range(80f, 160f)]
        public float bottomBarHeight = 120f;

        [Tooltip("Padding del PiP desde la esquina")]
        public Vector2 pipPadding = new Vector2(20f, 20f);

        [Header("Posición del PiP")]
        [Tooltip("Esquina donde aparece el PiP de webcam")]
        public PiPPosition pipPosition = PiPPosition.BottomRight;

        // ─────────────────────────────────────────────
        // Animaciones
        // ─────────────────────────────────────────────

        [Header("Animaciones de Botones")]
        [Tooltip("Escala del pulso del botón de llamar")]
        [Range(1.05f, 1.25f)]
        public float pulsarEscalaMax = 1.15f;

        [Tooltip("Velocidad del pulso (ciclos por segundo)")]
        [Range(0.5f, 2f)]
        public float pulsarVelocidad = 0.8f;

        [Tooltip("Escala al presionar un botón")]
        [Range(0.85f, 0.98f)]
        public float botonPressedScale = 0.92f;

        [Tooltip("Duración de la animación de press")]
        [Range(0.05f, 0.2f)]
        public float botonPressDuration = 0.1f;

        [Header("Transiciones de Escena")]
        [Tooltip("Duración del fade entre escenas")]
        [Range(0.2f, 1f)]
        public float fadeTransitionDuration = 0.4f;

        [Tooltip("Curva de animación para transiciones")]
        public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        // ─────────────────────────────────────────────
        // Animación de Ring (CallingScene)
        // ─────────────────────────────────────────────

        [Header("Animación de Ring")]
        [Tooltip("Número de círculos en la animación de ring")]
        [Range(2, 5)]
        public int ringCircles = 3;

        [Tooltip("Escala máxima de cada círculo de ring")]
        [Range(1.5f, 3f)]
        public float ringMaxScale = 2f;

        [Tooltip("Duración de cada ciclo de ring")]
        [Range(0.5f, 2f)]
        public float ringCycleDuration = 1.2f;

        [Tooltip("Color de los círculos de ring")]
        public Color ringColor = new Color(0.565f, 0.933f, 0.565f, 0.5f); // Verde semitransparente

        // ─────────────────────────────────────────────
        // Responsive Design (Fire HD 8 = 1280x800)
        // ─────────────────────────────────────────────

        [Header("Responsive Design")]
        [Tooltip("Resolución de referencia para el diseño")]
        public Vector2 referenceResolution = new Vector2(1280f, 800f);

        [Tooltip("Modo de coincidencia para Canvas Scaler")]
        [Range(0f, 1f)]
        public float matchWidthOrHeight = 0.5f;

        [Tooltip("Padding seguro para notches y barras de navegación")]
        public RectOffset safePadding = new RectOffset(20, 20, 40, 20);

        // ─────────────────────────────────────────────
        // Métodos de Utilidad
        // ─────────────────────────────────────────────

        /// <summary>
        /// Devuelve el color apropiado para un botón según su tipo.
        /// </summary>
        public Color GetButtonColor(ButtonType tipo)
        {
            return tipo switch
            {
                ButtonType.Primary => rosaPastel,
                ButtonType.Secondary => verdePastel,
                ButtonType.Danger => rojoColgar,
                ButtonType.Special => dorado,
                ButtonType.Play => purpuraPastel,
                _ => rosaPastel
            };
        }

        /// <summary>
        /// Devuelve el tamaño apropiado para un botón según su tipo.
        /// </summary>
        public Vector2 GetButtonSize(ButtonType tipo)
        {
            return tipo switch
            {
                ButtonType.Primary => botonLlamarSize,
                ButtonType.Secondary => botonCancelarSize,
                ButtonType.Danger => botonColgarSize,
                ButtonType.Control => botonControlSize,
                ButtonType.Settings => botonSettingsSize,
                _ => botonControlSize
            };
        }

        /// <summary>
        /// Calcula el tamaño del área del Bunny basado en la resolución de pantalla.
        /// </summary>
        public Vector2 CalculateBunnyAreaSize(Vector2 screenSize)
        {
            float height = screenSize.y - bottomBarHeight;
            float width = screenSize.x * bunnyAreaPercent;
            return new Vector2(width, height);
        }

        /// <summary>
        /// Calcula el tamaño del PiP de webcam basado en la resolución de pantalla.
        /// </summary>
        public Vector2 CalculatePiPSize(Vector2 screenSize)
        {
            float size = Mathf.Min(screenSize.x, screenSize.y) * webcamPiPPercent;
            // Mantener aspect ratio 4:3 para webcam
            return new Vector2(size, size * 0.75f);
        }

        /// <summary>
        /// Devuelve la posición anclada para el PiP según la configuración.
        /// </summary>
        public Vector2 GetPiPAnchorPosition()
        {
            return pipPosition switch
            {
                PiPPosition.TopLeft => new Vector2(0f, 1f),
                PiPPosition.TopRight => new Vector2(1f, 1f),
                PiPPosition.BottomLeft => new Vector2(0f, 0f),
                PiPPosition.BottomRight => new Vector2(1f, 0f),
                _ => new Vector2(1f, 0f)
            };
        }
    }

    /// <summary>
    /// Tipos de botón para aplicar estilos consistentes.
    /// </summary>
    public enum ButtonType
    {
        Primary,    // Botón principal (llamar)
        Secondary,  // Botón secundario (cancelar)
        Danger,     // Botón de peligro (colgar)
        Special,    // Botón especial (dorado)
        Control,    // Botón de control (mic, jugar)
        Settings,   // Botón pequeño de settings
        Play        // Botón de jugar
    }

    /// <summary>
    /// Posiciones posibles para el Picture-in-Picture de webcam.
    /// </summary>
    public enum PiPPosition
    {
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight
    }
}
