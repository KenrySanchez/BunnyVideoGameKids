using NUnit.Framework;
using UnityEngine;
using ConejoPascua.Data;

namespace ConejoPascua.Tests.EditMode
{
    /// <summary>
    /// Tests de modo edición (EditMode) para BunnyConfig y BunnyEmotion.
    /// Estos tests se ejecutan sin necesidad de cargar ninguna escena.
    /// Se verifican valores por defecto del ScriptableObject y la integridad del enum.
    /// </summary>
    public class BunnyControllerTest
    {
        // ─────────────────────────────────────────────
        // Tests de BunnyConfig - Valores por defecto
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que un BunnyConfig creado en memoria tiene valores por defecto válidos.
        /// No requiere cargar escena ni prefabs: usa ScriptableObject.CreateInstance.
        /// </summary>
        [Test]
        public void BunnyConfig_DefaultValues_AreValid()
        {
            // Arrange: crear instancia en memoria (no se guarda en disco)
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Act: invocar IsValid() con los valores por defecto
            bool esValido = config.IsValid();

            // Assert: la configuración por defecto debe ser válida
            Assert.IsTrue(esValido,
                "BunnyConfig con valores por defecto debería ser válido.");

            // Limpiar la instancia de memoria para no dejar leaks
            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que el nombre por defecto del conejo no es null ni vacío.
        /// </summary>
        [Test]
        public void BunnyConfig_DefaultBunnyName_IsNotNullOrEmpty()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Act
            string nombre = config.BunnyName;

            // Assert
            Assert.IsFalse(string.IsNullOrEmpty(nombre),
                "El nombre por defecto del conejo no debe ser null ni vacío.");

            Assert.AreEqual("Conejito Pascua", nombre,
                "El nombre por defecto del conejo debería ser 'Conejito Pascua'.");

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que la velocidad de animación de hablar por defecto es mayor que cero.
        /// Una velocidad de 0 o negativa rompería las animaciones.
        /// </summary>
        [Test]
        public void BunnyConfig_DefaultTalkingAnimSpeed_IsGreaterThanZero()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Act
            float velocidad = config.TalkingAnimSpeed;

            // Assert
            Assert.Greater(velocidad, 0f,
                "La velocidad de animación de Talk debe ser mayor que 0.");

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que la velocidad de animación idle por defecto es mayor que cero.
        /// </summary>
        [Test]
        public void BunnyConfig_DefaultIdleAnimSpeed_IsGreaterThanZero()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Act
            float velocidad = config.IdleAnimSpeed;

            // Assert
            Assert.Greater(velocidad, 0f,
                "La velocidad de animación Idle debe ser mayor que 0.");

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que las duraciones de animación Happy y Sad son positivas.
        /// </summary>
        [Test]
        public void BunnyConfig_AnimationDurations_ArePositive()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Assert
            Assert.Greater(config.HappyAnimDuration, 0f,
                "La duración de la animación Happy debe ser positiva.");

            Assert.Greater(config.SadAnimDuration, 0f,
                "La duración de la animación Sad debe ser positiva.");

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que GetClipsForEmotion retorna un arreglo no-null para cada emoción,
        /// incluso cuando no hay clips configurados.
        /// </summary>
        [Test]
        public void BunnyConfig_GetClipsForEmotion_NeverReturnsNull()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Act & Assert: ninguna emoción debe devolver null (puede devolver arreglo vacío)
            Assert.IsNotNull(config.GetClipsForEmotion(BunnyEmotion.Idle),
                "GetClipsForEmotion(Idle) no debe retornar null.");

            Assert.IsNotNull(config.GetClipsForEmotion(BunnyEmotion.Talk),
                "GetClipsForEmotion(Talk) no debe retornar null.");

            Assert.IsNotNull(config.GetClipsForEmotion(BunnyEmotion.Happy),
                "GetClipsForEmotion(Happy) no debe retornar null.");

            Assert.IsNotNull(config.GetClipsForEmotion(BunnyEmotion.Sad),
                "GetClipsForEmotion(Sad) no debe retornar null.");

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que GetAnimSpeedForEmotion retorna valores positivos para todas las emociones.
        /// </summary>
        [Test]
        public void BunnyConfig_GetAnimSpeedForEmotion_ReturnsPositiveValues()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Act & Assert
            Assert.Greater(config.GetAnimSpeedForEmotion(BunnyEmotion.Idle), 0f,
                "La velocidad de animación para Idle debe ser positiva.");

            Assert.Greater(config.GetAnimSpeedForEmotion(BunnyEmotion.Talk), 0f,
                "La velocidad de animación para Talk debe ser positiva.");

            Assert.Greater(config.GetAnimSpeedForEmotion(BunnyEmotion.Happy), 0f,
                "La velocidad de animación para Happy debe ser positiva.");

            Assert.Greater(config.GetAnimSpeedForEmotion(BunnyEmotion.Sad), 0f,
                "La velocidad de animación para Sad debe ser positiva.");

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que el color por defecto del conejo es blanco (sin tinte).
        /// </summary>
        [Test]
        public void BunnyConfig_DefaultBunnyColor_IsWhite()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Assert
            Assert.AreEqual(Color.white, config.bunnyColor,
                "El color por defecto del conejo debería ser blanco (sin tinte).");

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que el retardo de saludo por defecto es un valor razonable (>= 0).
        /// </summary>
        [Test]
        public void BunnyConfig_DefaultGreetingDelay_IsNonNegative()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();

            // Assert
            Assert.GreaterOrEqual(config.GreetingDelay, 0f,
                "El retardo del saludo no puede ser negativo.");

            Object.DestroyImmediate(config);
        }

        // ─────────────────────────────────────────────
        // Tests del enum BunnyEmotion
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que el enum BunnyEmotion tiene exactamente los 4 valores esperados:
        /// Idle, Talk, Happy y Sad.
        /// Este test actúa como contrato: si alguien añade o elimina emociones sin actualizar
        /// los sistemas dependientes, el test fallará y lo alertará.
        /// </summary>
        [Test]
        public void BunnyEmotion_Enum_HasAllRequiredValues()
        {
            // Act: obtener todos los valores del enum
            BunnyEmotion[] valores = (BunnyEmotion[])System.Enum.GetValues(typeof(BunnyEmotion));

            // Assert: debe tener exactamente 4 emociones
            Assert.AreEqual(4, valores.Length,
                "BunnyEmotion debe tener exactamente 4 valores: Idle, Talk, Happy, Sad.");
        }

        /// <summary>
        /// Verifica que el enum contiene el valor Idle.
        /// </summary>
        [Test]
        public void BunnyEmotion_Enum_ContainsIdle()
        {
            // Assert
            Assert.IsTrue(System.Enum.IsDefined(typeof(BunnyEmotion), BunnyEmotion.Idle),
                "El enum BunnyEmotion debe contener el valor 'Idle'.");

            // Verificar también el valor numérico esperado
            Assert.AreEqual(0, (int)BunnyEmotion.Idle,
                "BunnyEmotion.Idle debe tener el valor entero 0.");
        }

        /// <summary>
        /// Verifica que el enum contiene el valor Talk.
        /// </summary>
        [Test]
        public void BunnyEmotion_Enum_ContainsTalk()
        {
            // Assert
            Assert.IsTrue(System.Enum.IsDefined(typeof(BunnyEmotion), BunnyEmotion.Talk),
                "El enum BunnyEmotion debe contener el valor 'Talk'.");

            Assert.AreEqual(1, (int)BunnyEmotion.Talk,
                "BunnyEmotion.Talk debe tener el valor entero 1.");
        }

        /// <summary>
        /// Verifica que el enum contiene el valor Happy.
        /// </summary>
        [Test]
        public void BunnyEmotion_Enum_ContainsHappy()
        {
            // Assert
            Assert.IsTrue(System.Enum.IsDefined(typeof(BunnyEmotion), BunnyEmotion.Happy),
                "El enum BunnyEmotion debe contener el valor 'Happy'.");

            Assert.AreEqual(2, (int)BunnyEmotion.Happy,
                "BunnyEmotion.Happy debe tener el valor entero 2.");
        }

        /// <summary>
        /// Verifica que el enum contiene el valor Sad.
        /// </summary>
        [Test]
        public void BunnyEmotion_Enum_ContainsSad()
        {
            // Assert
            Assert.IsTrue(System.Enum.IsDefined(typeof(BunnyEmotion), BunnyEmotion.Sad),
                "El enum BunnyEmotion debe contener el valor 'Sad'.");

            Assert.AreEqual(3, (int)BunnyEmotion.Sad,
                "BunnyEmotion.Sad debe tener el valor entero 3.");
        }

        /// <summary>
        /// Verifica que los valores del enum son parseables desde string (case-insensitive).
        /// Importante porque BunnyController.TraducirEmocion usa strings para cambiar estados.
        /// </summary>
        [Test]
        public void BunnyEmotion_Enum_IsParsableFromString()
        {
            // Act & Assert: parsear desde strings
            Assert.AreEqual(BunnyEmotion.Idle,
                System.Enum.Parse(typeof(BunnyEmotion), "Idle"),
                "Debe poder parsear 'Idle' a BunnyEmotion.Idle.");

            Assert.AreEqual(BunnyEmotion.Talk,
                System.Enum.Parse(typeof(BunnyEmotion), "Talk"),
                "Debe poder parsear 'Talk' a BunnyEmotion.Talk.");

            Assert.AreEqual(BunnyEmotion.Happy,
                System.Enum.Parse(typeof(BunnyEmotion), "Happy"),
                "Debe poder parsear 'Happy' a BunnyEmotion.Happy.");

            Assert.AreEqual(BunnyEmotion.Sad,
                System.Enum.Parse(typeof(BunnyEmotion), "Sad"),
                "Debe poder parsear 'Sad' a BunnyEmotion.Sad.");
        }

        /// <summary>
        /// Verifica que todos los valores del enum tienen nombres definidos (no son solo enteros sin nombre).
        /// </summary>
        [Test]
        public void BunnyEmotion_Enum_AllValuesHaveNames()
        {
            // Act
            string[] nombres = System.Enum.GetNames(typeof(BunnyEmotion));

            // Assert: ningún nombre debe ser null o vacío
            foreach (string nombre in nombres)
            {
                Assert.IsFalse(string.IsNullOrEmpty(nombre),
                    $"Todos los valores del enum BunnyEmotion deben tener nombre. Encontrado vacío: '{nombre}'");
            }
        }

        // ─────────────────────────────────────────────
        // Tests de integración BunnyConfig + BunnyEmotion
        // ─────────────────────────────────────────────

        /// <summary>
        /// Verifica que GetClipsForEmotion funciona correctamente con cada valor del enum.
        /// Test de integración que asegura consistencia entre el enum y el ScriptableObject.
        /// </summary>
        [Test]
        public void BunnyConfig_GetClipsForEmotion_WorksForAllEnumValues()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();
            BunnyEmotion[] todasLasEmociones = (BunnyEmotion[])System.Enum.GetValues(typeof(BunnyEmotion));

            // Act & Assert: GetClipsForEmotion no debe lanzar excepción para ningún valor del enum
            foreach (BunnyEmotion emocion in todasLasEmociones)
            {
                AudioClip[] clips = null;

                Assert.DoesNotThrow(
                    () => { clips = config.GetClipsForEmotion(emocion); },
                    $"GetClipsForEmotion({emocion}) no debe lanzar excepción.");

                Assert.IsNotNull(clips,
                    $"GetClipsForEmotion({emocion}) no debe retornar null.");
            }

            Object.DestroyImmediate(config);
        }

        /// <summary>
        /// Verifica que GetAnimSpeedForEmotion funciona con cada valor del enum.
        /// </summary>
        [Test]
        public void BunnyConfig_GetAnimSpeedForEmotion_WorksForAllEnumValues()
        {
            // Arrange
            BunnyConfig config = ScriptableObject.CreateInstance<BunnyConfig>();
            BunnyEmotion[] todasLasEmociones = (BunnyEmotion[])System.Enum.GetValues(typeof(BunnyEmotion));

            // Act & Assert
            foreach (BunnyEmotion emocion in todasLasEmociones)
            {
                float velocidad = 0f;

                Assert.DoesNotThrow(
                    () => { velocidad = config.GetAnimSpeedForEmotion(emocion); },
                    $"GetAnimSpeedForEmotion({emocion}) no debe lanzar excepción.");

                Assert.Greater(velocidad, 0f,
                    $"GetAnimSpeedForEmotion({emocion}) debe retornar un valor positivo.");
            }

            Object.DestroyImmediate(config);
        }
    }
}
