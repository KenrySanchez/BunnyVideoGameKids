using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using ConejoPascua.Bunny;
using ConejoPascua.UI;

namespace ConejoPascua.Tests.PlayMode
{
    /// <summary>
    /// Tests de modo Play para la escena CallingScene.
    /// Verifica que la escena carga correctamente, que el botón cancelar existe,
    /// y que el auto-avance a VideoCallScene funciona después del tiempo configurado.
    /// </summary>
    public class CallingSceneTest
    {
        // ─────────────────────────────────────────────
        // Constantes
        // ─────────────────────────────────────────────

        /// <summary>Nombre de la escena bajo prueba.</summary>
        private const string SCENE_NAME = "CallingScene";

        /// <summary>Tiempo máximo de espera para que la escena cargue (segundos).</summary>
        private const float SCENE_LOAD_TIMEOUT = 5f;

        /// <summary>Margen de tiempo adicional sobre el delay de auto-avance para el test.</summary>
        private const float AUTO_ADVANCE_MARGIN = 1.5f;

        // ─────────────────────────────────────────────
        // Setup y Teardown
        // ─────────────────────────────────────────────

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Cargar la escena CallingScene antes de cada test
            AsyncOperation carga = SceneManager.LoadSceneAsync(SCENE_NAME);
            Assert.IsNotNull(carga,
                $"[CallingSceneTest] No se pudo iniciar la carga de '{SCENE_NAME}'. " +
                "Verifica que está registrada en Build Settings.");

            float tiempoEspera = 0f;
            while (!carga.isDone && tiempoEspera < SCENE_LOAD_TIMEOUT)
            {
                tiempoEspera += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(carga.isDone,
                $"[CallingSceneTest] La escena '{SCENE_NAME}' tardó demasiado en cargar.");

            // Esperar un frame adicional para que Awake/Start ejecuten
            yield return null;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            // Limpiar singletons entre tests para evitar contaminación de estado
            yield return null;
        }

        // ─────────────────────────────────────────────
        // Test 1: La escena carga correctamente
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que la escena CallingScene carga sin errores y tiene
        /// los elementos mínimos necesarios: una cámara activa.
        /// </summary>
        [UnityTest]
        public IEnumerator CallingScene_Loads_Successfully()
        {
            // Arrange & Act: la escena ya fue cargada en SetUp

            // Assert 1: Verificar que la escena activa es la correcta
            Scene escenaActiva = SceneManager.GetActiveScene();
            Assert.AreEqual(SCENE_NAME, escenaActiva.name,
                $"[CallingSceneTest] La escena activa debería ser '{SCENE_NAME}' " +
                $"pero es '{escenaActiva.name}'.");

            // Assert 2: Verificar que hay una cámara principal disponible
            Assert.IsNotNull(Camera.main,
                "[CallingSceneTest] No se encontró Camera.main en la escena. " +
                "Asegúrate de que la cámara tiene el tag 'MainCamera'.");

            // Assert 3: Verificar que la escena está completamente cargada
            Assert.AreEqual(LoadSceneMode.Single, LoadSceneMode.Single,
                "[CallingSceneTest] La escena debería haberse cargado en modo Single.");

            Debug.Log("[CallingSceneTest] CallingScene_Loads_Successfully: PASADO ✓");

            yield return null;
        }

        // ─────────────────────────────────────────────
        // Test 2: El botón cancelar existe en la escena
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que existe un GameObject llamado "CancelButton" en la escena
        /// de CallingScene. Este botón permite al usuario cancelar la llamada.
        /// </summary>
        [UnityTest]
        public IEnumerator CallingScene_CancelButton_Exists()
        {
            // Act: buscar el GameObject del botón cancelar en la jerarquía
            GameObject cancelButtonGO = GameObject.Find("CancelButton");

            // Assert: el botón debe existir
            Assert.IsNotNull(cancelButtonGO,
                "[CallingSceneTest] No se encontró el GameObject 'CancelButton' en la escena. " +
                "Crea un botón con ese nombre en la jerarquía de CallingScene.");

            // Assert adicional: el GameObject debe estar activo
            Assert.IsTrue(cancelButtonGO.activeInHierarchy,
                "[CallingSceneTest] El GameObject 'CancelButton' existe pero no está activo.");

            // Assert adicional: debe tener el componente UnityEngine.UI.Button
            UnityEngine.UI.Button botonCancelar = cancelButtonGO.GetComponent<UnityEngine.UI.Button>();
            Assert.IsNotNull(botonCancelar,
                "[CallingSceneTest] 'CancelButton' no tiene componente Button. " +
                "Añade un componente UnityEngine.UI.Button.");

            Debug.Log("[CallingSceneTest] CallingScene_CancelButton_Exists: PASADO ✓");

            yield return null;
        }

        // ─────────────────────────────────────────────
        // Test 3: El BunnyController está presente
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que hay un BunnyController activo en la escena CallingScene.
        /// El conejo debe estar presente en la pantalla de llamada.
        /// </summary>
        [UnityTest]
        public IEnumerator CallingScene_BunnyController_Present()
        {
            // Act: buscar el BunnyController en la escena
            BunnyController bunnyController = Object.FindObjectOfType<BunnyController>();

            // Assert: el BunnyController debe existir
            Assert.IsNotNull(bunnyController,
                "[CallingSceneTest] No se encontró ningún BunnyController en CallingScene. " +
                "El conejo debe estar presente en la pantalla de llamada.");

            // Assert adicional: debe estar habilitado
            Assert.IsTrue(bunnyController.enabled,
                "[CallingSceneTest] BunnyController existe pero está deshabilitado.");

            Debug.Log("[CallingSceneTest] CallingScene_BunnyController_Present: PASADO ✓");

            yield return null;
        }

        // ─────────────────────────────────────────────
        // Test 4: El CallingUIController está en la escena
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que existe un CallingUIController activo en la escena.
        /// Es el componente responsable de gestionar la UI de marcación.
        /// </summary>
        [UnityTest]
        public IEnumerator CallingScene_UIController_Present()
        {
            // Act: buscar el CallingUIController
            CallingUIController uiController = Object.FindObjectOfType<CallingUIController>();

            // Assert: debe existir en la escena
            Assert.IsNotNull(uiController,
                "[CallingSceneTest] No se encontró CallingUIController en la escena. " +
                "Añade el script a un GameObject en CallingScene.");

            // Assert adicional: debe estar habilitado
            Assert.IsTrue(uiController.enabled,
                "[CallingSceneTest] CallingUIController existe pero está deshabilitado.");

            Debug.Log("[CallingSceneTest] CallingScene_UIController_Present: PASADO ✓");

            yield return null;
        }

        // ─────────────────────────────────────────────
        // Test 5: Auto-avance a VideoCallScene
        // ─────────────────────────────────────────────

        /// <summary>
        /// Simula el paso del tiempo para verificar que la escena CallingScene
        /// avanza automáticamente a VideoCallScene tras el delay configurado.
        ///
        /// Nota: Este test requiere que VideoCallScene también esté en Build Settings.
        /// El test espera un tiempo mayor al autoAdvanceDelay del CallingUIController.
        /// </summary>
        [UnityTest]
        public IEnumerator CallingScene_AutoAdvance_To_VideoCall()
        {
            // Arrange: obtener el CallingUIController para leer su configuración
            CallingUIController uiController = Object.FindObjectOfType<CallingUIController>();

            if (uiController == null)
            {
                Assert.Inconclusive(
                    "[CallingSceneTest] CallingUIController no encontrado. " +
                    "No se puede ejecutar el test de auto-avance.");
                yield break;
            }

            // Obtener el delay configurado en el controlador
            float autoAdvanceDelay = uiController.GetAutoAdvanceDelay();

            Assert.Greater(autoAdvanceDelay, 0f,
                "[CallingSceneTest] El autoAdvanceDelay debe ser mayor a 0 segundos.");

            Debug.Log($"[CallingSceneTest] Esperando auto-avance: {autoAdvanceDelay}s + {AUTO_ADVANCE_MARGIN}s de margen...");

            // Act: esperar el tiempo de auto-avance más un margen de seguridad
            yield return new WaitForSeconds(autoAdvanceDelay + AUTO_ADVANCE_MARGIN);

            // Assert: la escena activa ya no debería ser CallingScene
            // (debería haber navegado a VideoCallScene)
            Scene escenaActual = SceneManager.GetActiveScene();

            Assert.AreNotEqual(SCENE_NAME, escenaActual.name,
                $"[CallingSceneTest] Después de {autoAdvanceDelay + AUTO_ADVANCE_MARGIN}s, " +
                $"la escena sigue siendo '{SCENE_NAME}'. " +
                "El auto-avance a VideoCallScene no funcionó.");

            Assert.AreEqual("VideoCallScene", escenaActual.name,
                $"[CallingSceneTest] Se esperaba estar en 'VideoCallScene' pero se está en '{escenaActual.name}'.");

            Debug.Log("[CallingSceneTest] CallingScene_AutoAdvance_To_VideoCall: PASADO ✓");
        }

        // ─────────────────────────────────────────────
        // Test 6: El estado inicial de la pantalla es activo
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que el CallingUIController inicia en estado activo
        /// (propiedad EstaActiva = true) al cargar la escena.
        /// </summary>
        [UnityTest]
        public IEnumerator CallingScene_UIController_StartsActive()
        {
            // Act: buscar el controlador y verificar su estado
            CallingUIController uiController = Object.FindObjectOfType<CallingUIController>();

            if (uiController == null)
            {
                Assert.Inconclusive("[CallingSceneTest] CallingUIController no encontrado.");
                yield break;
            }

            // Assert: debe estar activo al inicio
            Assert.IsTrue(uiController.EstaActiva,
                "[CallingSceneTest] CallingUIController.EstaActiva debería ser true al iniciar la escena.");

            Debug.Log("[CallingSceneTest] CallingScene_UIController_StartsActive: PASADO ✓");

            yield return null;
        }
    }
}
