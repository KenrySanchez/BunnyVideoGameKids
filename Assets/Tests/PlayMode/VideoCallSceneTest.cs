using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using ConejoPascua.UI;
using ConejoPascua.Bunny;

namespace ConejoPascua.Tests.PlayMode
{
    /// <summary>
    /// Tests de modo Play para la escena VideoCallScene.
    /// Verifican que la escena carga correctamente, que los elementos
    /// críticos de UI están presentes y que el timer inicia en "00:00".
    ///
    /// NOTA: Estos tests requieren que VideoCallScene esté incluida
    /// en Build Settings (índice 2).
    /// </summary>
    public class VideoCallSceneTest
    {
        // ─────────────────────────────────────────────
        // Constantes
        // ─────────────────────────────────────────────

        /// <summary>Nombre exacto de la escena a cargar (debe coincidir con Build Settings).</summary>
        private const string SCENE_NAME = "VideoCallScene";

        /// <summary>Nombre del GameObject del botón de colgar en la escena.</summary>
        private const string HANG_UP_BUTTON_NAME = "HangUpButton";

        /// <summary>Nombre del GameObject del timer en la escena.</summary>
        private const string TIMER_TEXT_NAME = "CallTimerText";

        /// <summary>Valor inicial esperado del timer al comenzar la videollamada.</summary>
        private const string TIMER_INITIAL_VALUE = "00:00";

        /// <summary>
        /// Tiempo máximo en segundos para esperar que la escena cargue completamente.
        /// </summary>
        private const float SCENE_LOAD_TIMEOUT = 5f;

        // ─────────────────────────────────────────────
        // Setup y Teardown
        // ─────────────────────────────────────────────

        [SetUp]
        public void SetUp()
        {
            // Preparación previa a cada test (si se necesita)
            Debug.Log($"[VideoCallSceneTest] Iniciando test en escena: {SCENE_NAME}");
        }

        [TearDown]
        public void TearDown()
        {
            // Limpieza post-test: nada especial necesario ya que
            // Unity TestRunner recarga la escena automáticamente entre tests
            Debug.Log("[VideoCallSceneTest] Test finalizado.");
        }

        // ─────────────────────────────────────────────
        // Test 1: La escena carga correctamente
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que VideoCallScene se puede cargar y que la cámara principal
        /// está presente, lo que confirma que la escena está inicializada.
        /// </summary>
        [UnityTest]
        public IEnumerator VideoCallScene_Loads_Successfully()
        {
            // Arranque: cargar la escena de forma asíncrona
            AsyncOperation operacionCarga = SceneManager.LoadSceneAsync(SCENE_NAME);

            Assert.IsNotNull(
                operacionCarga,
                $"No se pudo iniciar la carga de '{SCENE_NAME}'. " +
                "¿Está incluida en Build Settings?");

            // Esperar a que la escena termine de cargarse
            float tiempoEsperado = 0f;
            while (!operacionCarga.isDone && tiempoEsperado < SCENE_LOAD_TIMEOUT)
            {
                tiempoEsperado += Time.deltaTime;
                yield return null;
            }

            // Verificar que la carga completó dentro del tiempo límite
            Assert.IsTrue(
                operacionCarga.isDone,
                $"La escena '{SCENE_NAME}' tardó más de {SCENE_LOAD_TIMEOUT}s en cargar.");

            // Dar un frame adicional para que los MonoBehaviour inicialicen
            yield return null;

            // Verificar que la cámara principal existe (indica escena válida)
            Camera camaraActual = Camera.main;
            Assert.IsNotNull(
                camaraActual,
                $"Camera.main es null después de cargar '{SCENE_NAME}'. " +
                "Asegúrate de que la escena tiene una cámara con tag 'MainCamera'.");

            // Verificar que la escena activa tiene el nombre correcto
            Scene escenaActiva = SceneManager.GetActiveScene();
            Assert.AreEqual(
                SCENE_NAME,
                escenaActiva.name,
                $"La escena activa es '{escenaActiva.name}' en lugar de '{SCENE_NAME}'.");

            Debug.Log($"[VideoCallSceneTest] ✓ La escena '{SCENE_NAME}' cargó correctamente.");
        }

        // ─────────────────────────────────────────────
        // Test 2: El botón de colgar existe en la escena
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que el botón "HangUpButton" existe en la escena VideoCallScene.
        /// Este botón es crítico para que el niño pueda terminar la videollamada.
        /// </summary>
        [UnityTest]
        public IEnumerator VideoCallScene_HangUpButton_Exists()
        {
            // Arranque: cargar la escena
            yield return SceneManager.LoadSceneAsync(SCENE_NAME);

            // Dar tiempo a que todos los objetos inicialicen
            yield return null;
            yield return null;

            // Buscar el botón de colgar por nombre en la jerarquía
            GameObject hangUpButtonGO = GameObject.Find(HANG_UP_BUTTON_NAME);

            Assert.IsNotNull(
                hangUpButtonGO,
                $"No se encontró un GameObject llamado '{HANG_UP_BUTTON_NAME}' en la escena. " +
                $"Crea un botón con ese nombre exacto en '{SCENE_NAME}'.");

            // Verificar que tiene el componente Button
            UnityEngine.UI.Button boton = hangUpButtonGO.GetComponent<UnityEngine.UI.Button>();
            Assert.IsNotNull(
                boton,
                $"El GameObject '{HANG_UP_BUTTON_NAME}' existe pero no tiene componente Button.");

            // Verificar que el botón está interactuable
            Assert.IsTrue(
                boton.interactable,
                $"El botón '{HANG_UP_BUTTON_NAME}' existe pero está deshabilitado (interactable = false).");

            Debug.Log($"[VideoCallSceneTest] ✓ Botón '{HANG_UP_BUTTON_NAME}' encontrado y activo.");
        }

        // ─────────────────────────────────────────────
        // Test 3: El timer comienza en "00:00"
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que el timer de la videollamada comienza mostrando "00:00"
        /// al iniciar la escena, antes de que transcurra el primer segundo.
        /// </summary>
        [UnityTest]
        public IEnumerator VideoCallScene_Timer_Starts_At_Zero()
        {
            // Arranque: cargar la escena
            yield return SceneManager.LoadSceneAsync(SCENE_NAME);

            // Esperar solo un frame (no un segundo completo, para capturar el valor inicial)
            yield return null;

            // Buscar el texto del timer en la escena
            GameObject timerGO = GameObject.Find(TIMER_TEXT_NAME);

            Assert.IsNotNull(
                timerGO,
                $"No se encontró un GameObject llamado '{TIMER_TEXT_NAME}' en '{SCENE_NAME}'. " +
                "Crea un TextMeshProUGUI con ese nombre para el timer.");

            // Obtener el componente TextMeshProUGUI
            TMPro.TextMeshProUGUI timerText = timerGO.GetComponent<TMPro.TextMeshProUGUI>();

            Assert.IsNotNull(
                timerText,
                $"El GameObject '{TIMER_TEXT_NAME}' existe pero no tiene componente TextMeshProUGUI.");

            // Verificar que el valor inicial es "00:00"
            Assert.AreEqual(
                TIMER_INITIAL_VALUE,
                timerText.text,
                $"El timer debería comenzar en '{TIMER_INITIAL_VALUE}' pero muestra '{timerText.text}'.");

            Debug.Log($"[VideoCallSceneTest] ✓ Timer inicia correctamente en '{TIMER_INITIAL_VALUE}'.");
        }

        // ─────────────────────────────────────────────
        // Test 4: VideoCallUIController está presente
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que el componente VideoCallUIController está presente en la escena.
        /// Este componente es el responsable de gestionar toda la lógica de la videollamada.
        /// </summary>
        [UnityTest]
        public IEnumerator VideoCallScene_VideoCallUIController_Present()
        {
            // Arranque: cargar la escena
            yield return SceneManager.LoadSceneAsync(SCENE_NAME);
            yield return null;

            // Buscar el componente en toda la escena
            VideoCallUIController controller = Object.FindObjectOfType<VideoCallUIController>();

            Assert.IsNotNull(
                controller,
                $"No se encontró el componente VideoCallUIController en '{SCENE_NAME}'. " +
                "Asegúrate de que algún GameObject en la escena tiene este componente.");

            Debug.Log("[VideoCallSceneTest] ✓ VideoCallUIController encontrado en la escena.");
        }

        // ─────────────────────────────────────────────
        // Test 5: El timer avanza después de 2 segundos
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que el timer de la videollamada avanza correctamente
        /// después de que transcurren 2 segundos reales de juego.
        /// </summary>
        [UnityTest]
        public IEnumerator VideoCallScene_Timer_Advances_After_Seconds()
        {
            // Arranque: cargar la escena
            yield return SceneManager.LoadSceneAsync(SCENE_NAME);
            yield return null;

            // Buscar el timer
            GameObject timerGO = GameObject.Find(TIMER_TEXT_NAME);

            // Si no existe el GameObject, saltamos el test con un mensaje
            if (timerGO == null)
            {
                Debug.LogWarning($"[VideoCallSceneTest] '{TIMER_TEXT_NAME}' no encontrado. " +
                                 "Saltando test de avance del timer.");
                yield break;
            }

            TMPro.TextMeshProUGUI timerText = timerGO.GetComponent<TMPro.TextMeshProUGUI>();

            if (timerText == null)
            {
                Debug.LogWarning("[VideoCallSceneTest] TextMeshProUGUI no encontrado en timer. " +
                                 "Saltando test.");
                yield break;
            }

            // Capturar valor inicial
            string valorInicial = timerText.text;

            // Esperar 2 segundos para que el timer avance al menos 1 tick
            yield return new WaitForSeconds(2f);

            // El timer debería haber cambiado del valor inicial
            // El valor inicial es "00:00", después de 2s debería ser "00:02" o más
            Assert.AreNotEqual(
                valorInicial,
                timerText.text,
                $"El timer no avanzó después de 2 segundos. " +
                $"Sigue mostrando: '{timerText.text}'.");

            Debug.Log($"[VideoCallSceneTest] ✓ Timer avanzó de '{valorInicial}' a '{timerText.text}'.");
        }

        // ─────────────────────────────────────────────
        // Test 6: BunnyController está presente en la escena
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que el BunnyController está presente en la VideoCallScene.
        /// El conejo debe estar activo durante la videollamada.
        /// </summary>
        [UnityTest]
        public IEnumerator VideoCallScene_BunnyController_Present()
        {
            // Arranque: cargar la escena
            yield return SceneManager.LoadSceneAsync(SCENE_NAME);
            yield return null;

            // Buscar el componente BunnyController en la escena
            BunnyController bunny = Object.FindObjectOfType<BunnyController>();

            Assert.IsNotNull(
                bunny,
                $"No se encontró BunnyController en '{SCENE_NAME}'. " +
                "El conejo debe estar presente durante la videollamada.");

            Debug.Log("[VideoCallSceneTest] ✓ BunnyController encontrado en VideoCallScene.");
        }
    }
}
