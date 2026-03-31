# 🔊 Audio del Conejo de Pascua

Esta carpeta contiene los clips de audio que usa el conejo durante la experiencia de videollamada.

---

## 📁 Estructura Esperada

```
Assets/Audio/Bunny/
├── Greetings/
│   ├── hola_amigo.wav
│   ├── hola_como_estas.wav
│   └── bienvenido_pascua.wav
├── Happy/
│   ├── que_divertido.wav
│   ├── me_alegra_verte.wav
│   └── genial.wav
├── Sad/
│   ├── nos_vemos_pronto.wav
│   ├── hasta_luego.wav
│   └── te_extranare.wav
└── Talking/
    ├── cuento_pascua_1.wav
    ├── cuento_pascua_2.wav
    ├── pregunta_favorita.wav
    └── chiste_pascua.wav
```

---

## 🎙️ Cómo Agregar Clips de Audio

### Paso 1: Preparar los archivos de audio

- **Formato recomendado:** `.wav` (sin compresión) para efectos cortos, `.mp3` u `.ogg` para clips largos
- **Sample rate:** 44100 Hz o 22050 Hz
- **Bit depth:** 16-bit
- **Canales:** Mono (recomendado para voz) o Stereo
- **Duración típica:** Entre 1 y 5 segundos por clip de voz

### Paso 2: Importar en Unity

1. Arrastra los archivos `.wav` / `.mp3` / `.ogg` a las subcarpetas correspondientes
2. En el **Inspector** de Unity, configura cada clip:
   - **Load Type:** `Compressed In Memory` (para voz)
   - **Compression Format:** `Vorbis` (mejor balance calidad/tamaño)
   - **Quality:** 70–80%
   - **Normalize:** Activa si los volúmenes son inconsistentes

### Paso 3: Asignar al BunnyConfig

1. Abre el ScriptableObject `Assets/ScriptableObjects/BunnyConfigData.asset`
2. Arrastra los clips a los arreglos correspondientes:
   - **Greeting Sounds** → clips de saludo
   - **Happy Sounds** → clips de felicidad
   - **Sad Sounds** → clips de despedida/tristeza
   - **Talking Sounds** → clips de conversación

---

## 🎯 Categorías de Clips

### 🐰 Saludos (`greetingSounds`)
Se reproducen al inicio de la videollamada cuando el conejo aparece.

**Ejemplos de contenido:**
- "¡Hola! ¡Qué alegría verte!"
- "¡Felices Pascuas, amigo!"
- "¡Estaba esperando tu llamada!"

**Cantidad recomendada:** 3–5 clips (se elige uno aleatoriamente cada vez)

---

### 😊 Felicidad (`happySounds`)
Se reproducen cuando el conejo reacciona positivamente.

**Ejemplos de contenido:**
- "¡Eso es genial!"
- "¡Me alegra mucho!"
- "¡Qué maravilloso!"

**Cantidad recomendada:** 3–6 clips

---

### 😢 Tristeza / Despedida (`sadSounds`)
Se reproducen al colgar la llamada o en momentos de tristeza.

**Ejemplos de contenido:**
- "¡Hasta pronto!"
- "Te voy a extrañar..."
- "Nos vemos la próxima vez"

**Cantidad recomendada:** 2–4 clips

---

### 💬 Conversación (`talkingSounds`)
Se reproducen en loop durante la videollamada mientras el conejo "habla".

**Ejemplos de contenido:**
- Cuentos cortos de Pascua
- Preguntas al niño ("¿Cuál es tu color favorito?")
- Datos curiosos sobre los conejos
- Canciones o rimas de Pascua

**Cantidad recomendada:** 5–10 clips (variedad para evitar repetición)

---

## ⚙️ Configuración de Import Settings Recomendada

### Para clips de voz (< 5 segundos):
```
Load Type: Compressed In Memory
Compression Format: Vorbis
Quality: 75
Sample Rate Setting: Override (22050 Hz)
```

### Para música de fondo (> 10 segundos):
```
Load Type: Streaming
Compression Format: Vorbis
Quality: 65
Sample Rate Setting: Preserve Sample Rate
```

---

## 📱 Consideraciones para Amazon Fire OS

- **Tamaño total de audio:** Mantener bajo < 50 MB para instalación rápida
- **Formato óptimo:** `.ogg` Vorbis para mejor compatibilidad con Android
- **Todos los assets son locales** — sin streaming online (cumplimiento COPPA)
- Evitar audio que requiera permisos de micrófono del dispositivo

---

## 🔒 COPPA Compliance

> ⚠️ **Importante:** Todos los clips de audio deben ser producidos internamente
> o licenciados apropiadamente. NO usar audio de terceros sin licencia comercial.
> NO incluir voces de niños reales sin consentimiento parental verificado.

---

## 🛠️ Script de Referencia

El componente que usa estos clips es:
- `Assets/Scripts/Bunny/BunnyAudioPlayer.cs` → reproduce clips individuales o aleatorios
- `Assets/Scripts/Core/AudioManager.cs` → gestiona volumen y canal de voz
- `Assets/Scripts/Data/BunnyConfig.cs` → ScriptableObject que referencia los clips