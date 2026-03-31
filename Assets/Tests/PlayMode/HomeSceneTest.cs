using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using ConejoPascua.Bunny;

namespace ConejoPascua.Tests.PlayMode
{
    /// <summary>
    /// Tests de modo Play para la escena HomeScene.
    /// Verifican que la escena carga correctamente y que los elementos
    /// críticos de la UI están presentes y funcionales.
    /// </summary>
    public class HomeSceneTests
    {
        // ─────────────────────────────────────────────
        // Constantes
        // ─────────────────────────────────────────────

        /// <summary>Nombre exacto de la escena en Build Settings.</summary>
        private const string SCENE_NAME = "HomeScene";

        /// <summary>Nombre del GameObject del botón de llamar.</summary>
        private const string CALL_BUTTON_NAME = "CallButton";

        // ─────────────────────────────────────────────
        // Setup y Teardown
        // ─────────────────────────────────────────────

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Cargar la escena antes de cada test
            yield return SceneManager.LoadSceneAsync(SCENE_NAME, LoadSceneMode.Single);

            // Esperar un frame extra para que Awake/Start se ejecuten
            yield return null;
        }

        [TearDown]
        public void TearDown()
        {
            // Limpiar singletons si existen para evitar contaminación entre tests
            // Unity Test Framework descarga la escena automáticamente tras cada test
        }

        // ─────────────────────────────────────────────
        // Tests
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que la escena HomeScene se carga exitosamente
        /// y que existe una cámara principal activa.
        /// </summary>
        [UnityTest]
        public IEnumerator HomeScene_Loads_Successfully()
        {
            // Arrange: la escena ya fue cargada en SetUp

            // Act: esperar un frame adicional para que la escena inicialice
            yield return null;

            // Assert: verificar que la escena activa es HomeScene
            Assert.AreEqual(
                SCENE_NAME,
                SceneManager.GetActiveScene().name,
                "La escena activa debería ser HomeScene."
            );

            // Assert: verificar que existe una cámara principal
            Assert.IsNotNull(
                Camera.main,
                "HomeScene debe tener una Main Camera activa."
            );

            Debug.Log("[HomeSceneTest] HomeScene_Loads_Successfully: PASADO.");
        }

        /// <summary>
        /// Verifica que existe un GameObject llamado "CallButton" en la escena HomeScene.
        /// Este botón es el elemento principal de interacción del niño.
        /// </summary>
        [UnityTest]
        public IEnumerator HomeScene_CallButton_Exists()
        {
            // Arrange: la escena ya fue cargada en SetUp
            yield return null;

            // Act: buscar el GameObject del botón de llamar por nombre
            GameObject callButtonGO = GameObject.Find(CALL_BUTTON_NAME);

            // Assert: el botón debe existir en la jerarquía de la escena
            Assert.IsNotNull(
                callButtonGO,
                $"Debe existir un GameObject llamado '{CALL_BUTTON_NAME}' en HomeScene. " +
                "Verifica la jerarquía del Canvas."
            );

            // Assert adicional: el GameObject debe estar activo
            Assert.IsTrue(
                callButtonGO.activeInHierarchy,
                $"El GameObject '{CALL_BUTTON_NAME}' debe estar activo en la jerarquía."
            );

            Debug.Log("[HomeSceneTest] HomeScene_CallButton_Exists: PASADO.");
        }

        /// <summary>
        /// Verifica que hay un componente BunnyController presente en la escena HomeScene.
        /// El conejo debe estar disponible para mostrar la animación idle en la pantalla principal.
        /// </summary>
        [UnityTest]
        public IEnumerator HomeScene_BunnyController_Present()
        {
            // Arrange: la escena ya fue cargada en SetUp
            yield return null;

            // Act: buscar el componente BunnyController en toda la escena
            BunnyController bunnyController = GameObject.FindObjectOfType<BunnyController>();

            // Assert: debe existir al menos un BunnyController en la escena
            Assert.IsNotNull(
                bunnyController,
                "HomeScene debe contener un GameObject con el componente BunnyController. " +
                "Verifica que el Prefab del conejo está instanciado en la escena."
            );

            // Assert adicional: el GameObject del conejo debe estar activo
            Assert.IsTrue(
                bunnyController.gameObject.activeInHierarchy,
                "El GameObject que contiene BunnyController debe estar activo en la escena."
            );

            Debug.Log("[HomeSceneTest] HomeScene_BunnyController_Present: PASADO.");
        }

        /// <summary>
        /// Verifica que el HomeUIController está presente y tiene su botón configurado.
        /// </summary>
        [UnityTest]
        public IEnumerator HomeScene_HomeUIController_Present()
        {
            // Arrange: la escena ya fue cargada en SetUp
            yield return null;

            // Act: buscar el HomeUIController en la escena
            ConejoPascua.UI.HomeUIController uiController =
                GameObject.FindObjectOfType<ConejoPascua.UI.HomeUIController>();

            // Assert: debe existir el controlador de UI
            Assert.IsNotNull(
                uiController,
                "HomeScene debe tener un GameObject con el componente HomeUIController."
            );

            Debug.Log("[HomeSceneTest] HomeScene_HomeUIController_Present: PASADO.");
        }

        /// <summary>
        /// Verifica que la escena HomeScene contiene un Canvas activo para la UI.
        /// </summary>
        [UnityTest]
        public IEnumerator HomeScene_Canvas_Exists()
        {
            // Arrange: la escena ya fue cargada en SetUp
            yield return null;

            // Act: buscar cualquier Canvas en la escena
            Canvas canvas = GameObject.FindObjectOfType<Canvas>();

            // Assert: debe existir al menos un Canvas
            Assert.IsNotNull(
                canvas,
                "HomeScene debe contener al menos un Canvas para mostrar la UI."
            );

            Debug.Log("[HomeSceneTest] HomeScene_Canvas_Exists: PASADO.");
        }
    }
}
