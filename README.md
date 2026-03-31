# 🐰 Conejo de Pascua Videollamada

> App interactiva para niños en Amazon Fire HD Kids Edition  
> Unity 2022.3 LTS · Android API 22+ · COPPA Compliant · Offline-First

---

## 📋 Descripción del Proyecto

**Conejo de Pascua Videollamada** es una aplicación para niños que simula una videollamada con un conejo animado de Pascua. El conejo reacciona con diferentes emociones (feliz, triste, hablando, en reposo) y reproduce audio sincronizado, creando una experiencia inmersiva y segura para los más pequeños.

### Características principales

- 🐰 Conejo animado con 4 emociones: Idle, Talk, Happy, Sad
- 📞 Flujo de 3 pantallas: Inicio → Llamando → Videollamada
- 🎵 Sistema de audio completo: BGM, SFX y voz del conejo
- 🔒 100% offline — sin datos enviados a servidores externos
- 👶 COPPA compliant — diseñado para niños menores de 13 años
- 🎨 Preparado para animaciones Rive (integración Fase 2)

---

## 🏗️ Estructura del Proyecto

```
Assets/
├── Scenes/
│   ├── HomeScene.unity        # Pantalla principal con botón "Llamar"
│   ├── CallingScene.unity     # Pantalla de "Marcando..." con puntos animados
│   └── VideoCallScene.unity   # Pantalla de videollamada activa con timer
│
├── Scripts/
│   ├── Core/
│   │   ├── AppSceneManager.cs # Singleton — navegación entre escenas con fade
│   │   ├── GameManager.cs     # Singleton — estado global (llamada, emoción)
│   │   └── AudioManager.cs    # Singleton — BGM, SFX y voz del conejo
│   ├── Bunny/
│   │   ├── BunnyController.cs # Orquestador principal del conejo
│   │   ├── BunnyAnimator.cs   # Wrapper de Animator + stub de Rive
│   │   └── BunnyAudioPlayer.cs# Reproducción de audio con callbacks
│   ├── UI/
│   │   ├── HomeUIController.cs      # UI de pantalla principal
│   │   ├── CallingUIController.cs   # UI de pantalla de marcación
│   │   └── VideoCallUIController.cs # UI de videollamada
│   └── Data/
│       └── BunnyConfig.cs     # ScriptableObject con toda la configuración
│
├── ScriptableObjects/
│   └── BunnyConfigData.asset  # Instancia del ScriptableObject en el proyecto
│
├── Animations/
│   └── Bunny/
│       ├── BunnyIdle.anim
│       ├── BunnyTalk.anim
│       ├── BunnyHappy.anim
│       └── BunnySad.anim
│
├── Audio/
│   └── Bunny/                 # Clips de audio del conejo (ver README.md)
│
├── RiveAnimations/            # Assets .riv del conejo (ver README.md)
│
├── Prefabs/
│   └── Bunny/
│       └── BunnyPrefab.prefab # Prefab del conejo con todos sus componentes
│
└── Tests/
    ├── PlayMode/              # Tests que requieren cargar escenas
    │   ├── HomeSceneTest.cs
    │   ├── CallingSceneTest.cs
    │   └── VideoCallSceneTest.cs
    └── EditMode/              # Tests que NO requieren cargar escenas
        └── BunnyControllerTest.cs
```

---

## ⚙️ Setup e Instalación

### Requisitos previos

| Herramienta | Versión mínima |
|---|---|
| Unity | 2022.3.x LTS |
| Android Build Support | Incluido en Unity Hub |
| Android SDK API | 22 (Android 5.1) |
| JDK | 11+ |

### Pasos de instalación

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/tu-empresa/conejo-pascua-videollamada.git
   cd conejo-pascua-videollamada
   ```

2. **Abrir en Unity Hub**
   - Abre Unity Hub
   - Haz click en **Add project from disk**
   - Selecciona la carpeta raíz del proyecto
   - Asegúrate de usar **Unity 2022.3.x LTS**

3. **Instalar dependencias**
   - Unity instalará automáticamente los paquetes desde `Packages/manifest.json`
   - Para verificar: `Window → Package Manager`
   - Dependencias principales:
     - `com.unity.textmeshpro` 3.0.6
     - `com.unity.inputsystem` 1.7.0
     - `com.unity.test-framework` 1.1.33
     - `app.rive.rive-unity` (desde npmjs)

4. **Configurar Build Settings**
   - `File → Build Settings`
   - Plataforma: **Android**
   - Agregar las 3 escenas en orden:
     - `Assets/Scenes/HomeScene.unity` (índice 0)
     - `Assets/Scenes/CallingScene.unity` (índice 1)
     - `Assets/Scenes/VideoCallScene.unity` (índice 2)

5. **Crear el BunnyConfig**
   - Click derecho en `Assets/ScriptableObjects/`
   - `Create → ConejoPascua → BunnyConfig`
   - Nombre: `BunnyConfigData`
   - Configura el nombre, colores y clips de audio

---

## 🐰 Cómo Agregar Assets del Conejo

### Modelo 3D / Sprite 2D

1. Coloca el modelo en `Assets/Prefabs/Bunny/`
2. Crea un Prefab con los componentes:
   - `BunnyController` (script)
   - `BunnyAnimator` (script)
   - `BunnyAudioPlayer` (script)
   - `Animator` (componente de Unity)
3. Crea un `Animator Controller` en `Assets/Animations/Bunny/`
4. Agrega los triggers: `Idle`, `Talk`, `Happy`, `Sad`

### Animaciones Unity (.anim)

Los triggers esperados en el Animator Controller son:
- `Idle` → Animación de reposo
- `Talk` → Animación de habla
- `Happy` → Animación de alegría
- `Sad` → Animación de tristeza

---

## 🎨 Cómo Agregar Animaciones Rive

Ver instrucciones detalladas en [`Assets/RiveAnimations/README.md`](Assets/RiveAnimations/README.md)

**Resumen rápido:**
1. Coloca el archivo `.riv` en `Assets/RiveAnimations/Bunny/`
2. Activa el modo Rive en `BunnyAnimator`: `SetRiveMode(true)`
3. Implementa el método `PlayRiveAnimation()` en `BunnyAnimator.cs`
4. Asigna el asset Rive al componente en el Inspector

---

## 🔊 Cómo Agregar Audio

Ver instrucciones detalladas en [`Assets/Audio/Bunny/README.md`](Assets/Audio/Bunny/README.md)

**Formatos recomendados:**
- `.ogg` para clips de voz (mejor compresión en Android)
- `.mp3` para música de fondo

**Configuración en BunnyConfig:**
- `Greeting Sounds` — Saludos al iniciar la llamada
- `Happy Sounds` — Reacciones de alegría
- `Sad Sounds` — Reacciones de tristeza  
- `Talking Sounds` — Frases durante la conversación

---

## 🤖 Build para Amazon Fire OS

### Configuración del Player Settings

```
Edit → Project Settings → Player → Android
```

| Setting | Valor |
|---|---|
| Company Name | TuEmpresa |
| Product Name | ConejoPascuaVideollamada |
| Bundle Version | 0.1.0 |
| Bundle Version Code | 1 |
| Minimum API Level | Android 5.1 (API 22) |
| Target API Level | Android 13 (API 33) |
| Scripting Backend | IL2CPP |
| Target Architectures | ARMv7 + ARM64 |
| Color Space | Linear |

### Configuración específica para Fire OS

Amazon Fire OS está basado en Android, pero requiere ajustes adicionales:

1. **No instalar desde Google Play** — El Fire HD no tiene Google Play Store
2. **Amazon AppStore** — Publicar a través del Amazon Developer Portal
3. **Permisos mínimos** — Solo los necesarios (sin permisos de red para COPPA)
4. **Orientación** — Landscape forzado (recomendado para Fire HD Kids)

### Comando de build desde terminal

```bash
# Generar APK de debug
Unity -batchmode -quit -projectPath /ruta/al/proyecto \
  -buildTarget Android \
  -executeMethod BuildScript.BuildAndroid

# Instalar en dispositivo Fire HD conectado por USB
adb install -r build/ConejoPascua.apk
```

---

## 🔒 COPPA Compliance

Este proyecto ha sido diseñado con los principios COPPA (Children's Online Privacy Protection Act) desde el inicio:

### ✅ Implementado

- **Sin conexión a internet** — La app funciona 100% offline
- **Sin analytics** — `m_SubmitAnalytics: 0` en ProjectSettings
- **Sin ads** — No se integran SDKs de publicidad
- **Sin compras in-app** — Sin lógica de monetización
- **Sin cookies/tracking** — No hay WebViews ni SDKs de terceros
- **Sin cámara/micrófono** — No se solicitan permisos de hardware sensible
- **Datos locales únicamente** — Las preferencias se guardan en `PlayerPrefs` local

### 📋 Verificación antes del lanzamiento

- [ ] Verificar que `AndroidManifest.xml` no incluye `INTERNET` permission
- [ ] Confirmar ausencia de SDKs de analytics (Firebase, Amplitude, etc.)
- [ ] Revisar que no hay endpoints HTTP/HTTPS en el código
- [ ] Consultar con asesor legal especializado en COPPA antes de publicar

---

## 🧪 Ejecutar Tests

### Desde Unity Editor

1. `Window → General → Test Runner`
2. Seleccionar **PlayMode** o **EditMode**
3. Click en **Run All**

### Tests disponibles

| Test | Tipo | Descripción |
|---|---|---|
| `HomeScene_Loads_Successfully` | PlayMode | Verifica carga de HomeScene |
| `HomeScene_CallButton_Exists` | PlayMode | Verifica botón "CallButton" |
| `HomeScene_BunnyController_Present` | PlayMode | Verifica BunnyController en escena |
| `CallingScene_Loads_Successfully` | PlayMode | Verifica carga de CallingScene |
| `CallingScene_CancelButton_Exists` | PlayMode | Verifica botón "CancelButton" |
| `CallingScene_AutoAdvance_To_VideoCall` | PlayMode | Verifica auto-avance a VideoCall |
| `VideoCallScene_Loads_Successfully` | PlayMode | Verifica carga de VideoCallScene |
| `VideoCallScene_HangUpButton_Exists` | PlayMode | Verifica botón "HangUpButton" |
| `VideoCallScene_Timer_Starts_At_Zero` | PlayMode | Verifica timer inicial "00:00" |
| `BunnyConfig_DefaultValues_AreValid` | EditMode | Verifica valores por defecto |
| `BunnyEmotion_Enum_HasAllRequiredValues` | EditMode | Verifica el enum de emociones |

---

## 🗺️ Arquitectura del Sistema

```
┌─────────────────────────────────────────────────────────┐
│                    APP FLOW                              │
│                                                          │
│  HomeScene ──────► CallingScene ──────► VideoCallScene   │
│      │                 │ (3s)               │            │
│      │                 └──── cancel ────►   │            │
│      │◄──────────────────────────── hang up ┘            │
└─────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│                 SINGLETON MANAGERS                       │
│                                                          │
│  AppSceneManager ──► Navegación con fade transitions     │
│  GameManager     ──► Estado global (IsCallActive, etc.)  │
│  AudioManager    ──► BGM + SFX + Voz del conejo          │
└─────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│                  BUNNY SYSTEM                            │
│                                                          │
│  BunnyController                                         │
│    ├── BunnyAnimator (Unity Animator / Rive stub)        │
│    ├── BunnyAudioPlayer (clips + callbacks)              │
│    └── BunnyConfig (ScriptableObject — datos)            │
└─────────────────────────────────────────────────────────┘
```

---

## 🗓️ Roadmap

### Fase 1 (Actual) — Estructura base ✅
- [x] Arquitectura de escenas y managers
- [x] Sistema de emociones del conejo
- [x] UI Controllers para las 3 escenas
- [x] Tests unitarios y de integración
- [x] Configuración de build para Fire OS

### Fase 2 — Assets y Rive
- [ ] Integrar modelo/sprite del conejo
- [ ] Implementar animaciones Rive (`PlayRiveAnimation()`)
- [ ] Agregar clips de audio del conejo
- [ ] Diseñar fondos de cada escena
- [ ] Agregar música de fondo festiva

### Fase 3 — Polish
- [ ] Efectos de partículas (confetti en Happy)
- [ ] Haptic feedback en botones
- [ ] Onboarding tutorial para el niño
- [ ] Accesibilidad (tamaños de fuente, contraste)
- [ ] Localización (español, inglés, portugués)

### Fase 4 — Distribución
- [ ] Amazon AppStore listing
- [ ] Capturas de pantalla y video de tienda
- [ ] Certificación COPPA formal
- [ ] Beta testing con grupo de niños

---

## 🤝 Contribución

1. Fork del repositorio
2. Crear rama: `git checkout -b feature/mi-feature`
3. Commit: `git commit -m "feat: descripción de la feature"`
4. Push: `git push origin feature/mi-feature`
5. Abrir Pull Request

### Convenciones de commits

```
feat:     Nueva funcionalidad
fix:      Corrección de bug
docs:     Cambios en documentación
style:    Cambios de formato (sin cambios de lógica)
refactor: Refactoring de código
test:     Añadir o modificar tests
chore:    Tareas de mantenimiento
```

---

## 📄 Licencia

Copyright © 2024 TuEmpresa. Todos los derechos reservados.

---

## 📞 Contacto

Para preguntas sobre el proyecto, contactar al equipo de desarrollo en tu-empresa.com