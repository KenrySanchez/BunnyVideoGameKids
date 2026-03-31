# 🎨 Rive Animations — Conejo de Pascua

Esta carpeta contiene los archivos `.riv` de las animaciones del conejo
creadas con la herramienta [Rive](https://rive.app).

---

## 📁 Estructura Esperada

```
Assets/RiveAssets/
└── Bunny/
    ├── bunny_main.riv          # Archivo principal con todas las animaciones
    └── bunny_expressions.riv   # Archivo opcional de expresiones faciales
```

---

## 🛠️ Cómo Agregar Archivos .riv

### Paso 1: Crear o exportar el archivo .riv

1. Abre [rive.app](https://rive.app) o usa el editor de escritorio
2. Diseña el conejo con los siguientes **estados de animación**:
   - `idle`  → El conejo respira y parpadea suavemente
   - `talk`  → El conejo mueve la boca y gesticula
   - `happy` → El conejo salta o hace gestos de alegría
   - `sad`   → El conejo baja las orejas y muestra tristeza
3. Crea una **State Machine** llamada `BunnyStateMachine`
4. Agrega un **input de tipo trigger o string** llamado `BunnyState`
5. Exporta el archivo como `.riv`

### Paso 2: Importar en Unity

1. Arrastra el archivo `.riv` a `Assets/RiveAssets/Bunny/`
2. Unity detectará automáticamente el asset si el paquete `rive-unity` está instalado
3. En el **Inspector** verás una preview del asset Rive

### Paso 3: Activar Rive en BunnyAnimator

Abre `Assets/Scripts/Bunny/BunnyAnimator.cs` y busca el método stub:

```csharp
public void PlayRiveAnimation(string stateName)
{
    // ── IMPLEMENTACIÓN PENDIENTE ──
    // Reemplaza este cuerpo con la llamada a la API de rive-unity
}
```

Implementa el método con la API de rive-unity. Ejemplo de implementación:

```csharp
// Usando rive-unity v0.1.x
// 1. Agrega el campo en la clase:
[SerializeField] private Rive.Asset riveAsset;
private Rive.File riveFile;
private Rive.Artboard artboard;
private Rive.StateMachine stateMachine;

// 2. En Awake o Start:
private void InicializarRive()
{
    if (riveAsset == null) return;
    riveFile      = Rive.File.Load(riveAsset);
    artboard      = riveFile.Artboard(0);
    stateMachine  = artboard?.StateMachine("BunnyStateMachine");
}

// 3. En PlayRiveAnimation:
public void PlayRiveAnimation(string stateName)
{
    if (stateMachine == null)
    {
        Debug.LogWarning("[BunnyAnimator] StateMachine Rive no inicializada.");
        return;
    }
    // Setear el input de texto/trigger según el estado
    stateMachine.GetInput<Rive.StringInput>("BunnyState")?.SetValue(stateName);
}
```

### Paso 4: Activar el modo Rive

En el Inspector del Prefab del conejo o desde código:

```csharp
bunnyAnimator.SetRiveMode(true);
```

---

## 📐 Especificaciones Recomendadas del Asset .riv

| Propiedad | Valor recomendado |
|---|---|
| Resolución del artboard | 512 × 512 px |
| FPS de las animaciones | 60 fps |
| Nombre de la State Machine | `BunnyStateMachine` |
| Input de control de estado | `BunnyState` (String) |
| Estados requeridos | `idle`, `talk`, `happy`, `sad` |
| Tamaño máximo del archivo | < 2 MB |

---

## 🔄 Fallback al Animator Estándar

Si el archivo `.riv` no está disponible o Rive no está inicializado,
`BunnyAnimator` hace **fallback automático** al `Animator` estándar de Unity.

Esto permite que la app funcione sin el asset Rive durante el desarrollo.

---

## 📦 Paquete rive-unity

El paquete está referenciado en `Packages/manifest.json`:

```json
{
  "scopedRegistries": [
    {
      "name": "npmjs",
      "url": "https://registry.npmjs.org",
      "scopes": ["app.rive"]
    }
  ],
  "dependencies": {
    "app.rive.rive-unity": "0.1.171"
  }
}
```

**Documentación oficial:** https://help.rive.app/runtimes/overview/unity

---

## 🔒 COPPA Compliance

> ✅ Los assets Rive son archivos locales — no requieren conexión a internet.
> No hay telemetría ni llamadas a servidores de Rive en runtime.

---

## 🧪 Verificar la Integración

Una vez implementado, ejecuta el test de EditMode:

```
Window → General → Test Runner → EditMode → BunnyControllerTest
```

Y verifica en Play Mode que las animaciones Rive responden correctamente
a los cambios de emoción del `GameManager`.