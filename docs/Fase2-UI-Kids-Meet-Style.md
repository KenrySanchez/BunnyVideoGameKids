# Fase 2: UI Kids Meet-Style

## Resumen

Esta fase implementa una interfaz de usuario estilo Google Meet diseñada específicamente para niños. El diseño prioriza:

- **Botones gigantes** fáciles de tocar
- **Colores pasteles** amigables y no agresivos
- **Animaciones suaves** que dan feedback visual
- **Layout responsive** optimizado para Fire HD 8 (1280x800)

---

## Archivos Creados

### 1. `Assets/Scripts/Data/UIConfig.cs`

ScriptableObject que centraliza toda la configuración visual de la app.

#### Paleta de Colores

| Color | Hex | Uso |
|-------|-----|-----|
| Rosa Pastel | `#FFB6C1` | Botón principal (llamar) |
| Verde Pastel | `#90EE90` | Botones secundarios, mic activo |
| Dorado | `#FFD700` | Acentos, borde PiP |
| Rojo Colgar | `#FF6B6B` | Botón colgar, mic muted |
| Azul Fondo | `#E8F4FD` | Fondos de pantalla |
| Púrpura Pastel | `#DDA0DD` | Botón de jugar |
| Blanco Cremoso | `#FFFEF5` | Textos sobre fondos oscuros |

#### Tamaños de Botones (píxeles)

```csharp
botonLlamarSize = (400, 120)    // Gigante para niños
botonColgarSize = (180, 80)     // Grande, rojo
botonControlSize = (100, 100)   // Mic, Jugar
botonSettingsSize = (60, 60)    // Pequeño, esquina
```

#### Configuración de Layout VideoCall

```csharp
bunnyAreaPercent = 0.70f     // 70% pantalla para Bunny
webcamPiPPercent = 0.25f     // 25% para PiP webcam
bottomBarHeight = 120f        // Altura barra controles
```

#### Métodos de Utilidad

```csharp
Color GetButtonColor(ButtonType tipo)
Vector2 GetButtonSize(ButtonType tipo)
Vector2 CalculateBunnyAreaSize(Vector2 screenSize)
Vector2 CalculatePiPSize(Vector2 screenSize)
Vector2 GetPiPAnchorPosition()
```

---

### 2. `Assets/Scripts/UI/UITransitionManager.cs`

Sistema de animaciones estilo DOTween sin dependencias externas.

#### Ease Types Disponibles

```csharp
public enum EaseType
{
    Linear,
    EaseInQuad, EaseOutQuad, EaseInOutQuad,
    EaseInCubic, EaseOutCubic, EaseInOutCubic,
    EaseInElastic, EaseOutElastic,
    EaseOutBack, EaseInOutBack
}
```

#### Animaciones de Escala

```csharp
// Animar escala genérica
AnimateScale(Transform target, Vector3 from, Vector3 to, float duration, EaseType ease)

// Pulso continuo (ideal para botones kids)
StartPulse(Transform target, float minScale, float maxScale, float speed)

// Pop in con bounce (aparición)
PopIn(Transform target, float duration = 0.4f)

// Pop out (desaparición)
PopOut(Transform target, float duration = 0.3f)

// Efecto de botón presionado
ButtonPress(Transform target, float pressScale = 0.92f, float duration = 0.1f)
```

#### Animaciones de Fade

```csharp
FadeIn(CanvasGroup canvasGroup, float duration = 0.3f)
FadeOut(CanvasGroup canvasGroup, float duration = 0.3f)
Fade(CanvasGroup canvasGroup, float from, float to, float duration)
FadeImage(Image image, float fromAlpha, float toAlpha, float duration)
```

#### Animaciones de Movimiento

```csharp
Move(RectTransform target, Vector2 from, Vector2 to, float duration)
SlideIn(RectTransform target, SlideDirection direction, float duration = 0.4f)
SlideOut(RectTransform target, SlideDirection direction, float duration = 0.3f)
```

#### Efecto Ring (CallingScene)

```csharp
// Círculos expandiéndose para efecto de "llamando"
StartRingEffect(Transform[] rings, float maxScale, float duration, Color ringColor)
```

#### Otras Animaciones

```csharp
AnimateColor(Image image, Color from, Color to, float duration)
Shake(Transform target, float intensity = 10f, float duration = 0.3f)
Delay(float seconds, Action callback)
```

---

## Archivos Modificados

### 3. `Assets/Scripts/UI/HomeUIController.cs`

#### Nuevas Referencias UI

```csharp
[SerializeField] private Image callButtonImage;        // Para aplicar colores
[SerializeField] private Image settingsIcon;           // Icono settings
[SerializeField] private GameObject pinPanel;          // Panel entrada PIN
[SerializeField] private CanvasGroup mainCanvasGroup;  // Para transiciones
[SerializeField] private UIConfig uiConfig;            // Configuración estilos
```

#### Nuevos Métodos

| Método | Descripción |
|--------|-------------|
| `AplicarEstilosUI()` | Aplica colores y tamaños de UIConfig |
| `AnimacionEntrada()` | Fade in + Pop in del botón |
| `AnimarPulsoBotonMejorado()` | Breathing effect suave |
| `TogglePinPanel(bool)` | Muestra/oculta panel PIN con animación |
| `AnimacionBotonPresionado()` | Efecto press antes de navegar |
| `ClosePinPanel()` | Cierra panel PIN (público) |

#### Flujo de Entrada

```
Start()
  └── AplicarEstilosUI()
  └── InicializarTextos()
  └── ConfigurarBotonLlamar()
  └── ConfigurarBotonSettings()
  └── AnimacionEntrada()
        └── Fade in canvas (0.4s)
        └── Wait (0.2s)
        └── Pop in botón gigante (0.5s)
        └── Iniciar pulso continuo
```

---

### 4. `Assets/Scripts/UI/CallingUIController.cs`

#### Nuevas Referencias UI

```csharp
[SerializeField] private Image cancelButtonImage;
[SerializeField] private Image[] ringCircles;          // Círculos para ring effect
[SerializeField] private RectTransform avatarContainer;
[SerializeField] private Image bunnyAvatarImage;
[SerializeField] private CanvasGroup mainCanvasGroup;
[SerializeField] private UIConfig uiConfig;
```

#### Nuevos Métodos

| Método | Descripción |
|--------|-------------|
| `AplicarEstilosUI()` | Aplica colores de UIConfig |
| `AnimacionEntrada()` | Fade in + Pop in avatar |
| `IniciarAnimacionRing()` | Inicia efecto ring |
| `AnimarRingCircles()` | Coroutine de círculos expandiéndose |
| `AnimarCirculoIndividual()` | Expande y desvanece un círculo |
| `AnimarPulsoAvatar()` | Pulso suave del avatar |
| `AnimacionSalida()` | Fade out antes de navegar |

#### Efecto Ring

```
┌─────────────────────────────┐
│                             │
│      ╭───────────────╮      │
│     ╱  ╭───────────╮  ╲     │
│    ╱  ╱  ╭───────╮  ╲  ╲    │
│   │  │  │ AVATAR │  │  │    │  ← Círculos expandiéndose
│    ╲  ╲  ╰───────╯  ╱  ╱    │     secuencialmente
│     ╲  ╰───────────╯  ╱     │
│      ╰───────────────╯      │
│                             │
│       Llamando...           │
│                             │
│      [ CANCELAR ]           │
└─────────────────────────────┘
```

---

### 5. `Assets/Scripts/UI/VideoCallUIController.cs`

#### Nuevas Referencias UI

```csharp
// Área del Bunny (70%)
[SerializeField] private RectTransform bunnyContainer;
[SerializeField] private Image bunnyBackgroundImage;

// PiP Webcam (25%)
[SerializeField] private RectTransform webcamPiPContainer;
[SerializeField] private RawImage webcamDisplay;
[SerializeField] private Image pipBorderImage;
[SerializeField] private TextMeshProUGUI webcamPlaceholderText;

// Barra de Controles
[SerializeField] private RectTransform bottomControlBar;
[SerializeField] private Button micButton;
[SerializeField] private Image micButtonImage;
[SerializeField] private Image micOnIcon;
[SerializeField] private Image micOffIcon;
[SerializeField] private Button playButton;
[SerializeField] private Image playButtonImage;
[SerializeField] private Image hangUpButtonImage;

// Configuración
[SerializeField] private CanvasGroup mainCanvasGroup;
[SerializeField] private UIConfig uiConfig;
```

#### Nuevos Estados

```csharp
private bool _micEnabled = true;
private bool _entryAnimationCompleted = false;
private bool _isHangingUp = false;
```

#### Nuevos Métodos

| Método | Descripción |
|--------|-------------|
| `AplicarEstilosUI()` | Aplica colores de UIConfig a todos los elementos |
| `ConfigurarLayoutResponsive()` | Calcula tamaños según resolución |
| `AnimacionEntrada()` | Secuencia: fade → slide bar → pop PiP |
| `ConfigurarBotonMic()` | Setup listener mic toggle |
| `ConfigurarBotonPlay()` | Setup listener botón jugar |
| `OnMicButtonPressed()` | Toggle mic on/off con animación |
| `ActualizarEstadoMic()` | Actualiza iconos y colores mic |
| `OnPlayButtonPressed()` | Inicia interacción con conejo |
| `VolverAHablarDespuesDeJugar()` | Continúa conversación post-juego |
| `AnimacionSalida()` | Secuencia: press → pop out → slide out → fade |
| `NavegarAHome()` | Navega a HomeScene |

#### Layout VideoCall

```
┌─────────────────────────────────────────────┐
│                                    ┌──────┐ │
│                                    │ PiP  │ │ ← 25% Webcam
│                                    │ niño │ │    (esquina)
│                                    └──────┘ │
│                                             │
│              ┌─────────────┐                │
│              │             │                │
│              │   BUNNY     │                │ ← 70% Bunny
│              │   (grande)  │                │    (centro)
│              │             │                │
│              └─────────────┘                │
│                                             │
├─────────────────────────────────────────────┤
│  [MIC]      [JUGAR]           [COLGAR]      │ ← Barra controles
│  verde      púrpura           ROJO GRANDE   │    (120px altura)
└─────────────────────────────────────────────┘
```

---

## Flujo de Animaciones

### HomeScene → CallingScene

```
1. Usuario presiona botón gigante
2. ButtonPress animation (scale down/up)
3. Botón se deshabilita
4. Navega a CallingScene
5. CallingScene: Fade in + Pop in avatar
6. Ring effect comienza
7. Auto-avance después de 3s
```

### CallingScene → VideoCallScene

```
1. Auto-avance o conexión exitosa
2. Fade in canvas principal
3. Slide in barra de controles (desde abajo)
4. Pop in PiP de webcam
5. Bunny saluda (PlayGreeting)
6. Timer inicia
7. Auto-speak loop comienza
```

### VideoCallScene → HomeScene

```
1. Usuario presiona botón COLGAR
2. ButtonPress animation (rojo)
3. Todos los botones se deshabilitan
4. Pop out PiP
5. Slide out barra de controles
6. Fade out canvas
7. Navega a HomeScene
```

---

## Cómo Usar UIConfig

### En Unity Editor

1. Crear asset: `Assets > Create > ConejoPascua > UI Config`
2. Configurar colores, tamaños y animaciones en el Inspector
3. Asignar el asset a cada UI Controller

### En Código

```csharp
// Obtener color de botón
Color color = uiConfig.GetButtonColor(ButtonType.Primary);

// Obtener tamaño de botón
Vector2 size = uiConfig.GetButtonSize(ButtonType.Danger);

// Calcular área del Bunny
Vector2 bunnyArea = uiConfig.CalculateBunnyAreaSize(new Vector2(1280, 800));

// Obtener posición del PiP
Vector2 pipAnchor = uiConfig.GetPiPAnchorPosition();
```

---

## Requisitos para Fase 3

Para completar la integración visual, se necesitan:

1. **Assets de Rive**: Animaciones vectoriales del Bunny
2. **Audio clips**: Voces y efectos de sonido
3. **Sprites/Texturas**:
   - Iconos de micrófono (on/off)
   - Icono de jugar
   - Icono de colgar
   - Avatar del Bunny para CallingScene
   - Background images
4. **Fuentes**: TextMeshPro fonts kids-friendly

---

## Notas de Implementación

### Compatibilidad

- Unity 2022.3 LTS
- Target: Android (Fire HD 8)
- Sin dependencias externas (DOTween no requerido)

### Performance

- Animaciones usan coroutines estándar de Unity
- UITransitionManager es singleton con DontDestroyOnLoad
- Cleanup automático de coroutines en OnDestroy

### Accesibilidad

- Botones gigantes (mínimo 100x100 para controles)
- Colores con suficiente contraste
- Animaciones no demasiado rápidas
- Feedback visual en cada interacción
