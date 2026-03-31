using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ConejoPascua.UI
{
    /// <summary>
    /// UITransitionManager - Sistema de transiciones suaves estilo DOTween.
    /// Proporciona animaciones fluidas para UI sin dependencias externas.
    /// Incluye: fade, scale, move, pulse, ring effect, y más.
    /// </summary>
    public class UITransitionManager : MonoBehaviour
    {
        // ─────────────────────────────────────────────
        // Singleton
        // ─────────────────────────────────────────────

        private static UITransitionManager _instance;
        public static UITransitionManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<UITransitionManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("UITransitionManager");
                        _instance = go.AddComponent<UITransitionManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // ─────────────────────────────────────────────
        // Ease Functions (DOTween-style)
        // ─────────────────────────────────────────────

        public enum EaseType
        {
            Linear,
            EaseInQuad,
            EaseOutQuad,
            EaseInOutQuad,
            EaseInCubic,
            EaseOutCubic,
            EaseInOutCubic,
            EaseInElastic,
            EaseOutElastic,
            EaseOutBack,
            EaseInOutBack
        }

        public static float Ease(float t, EaseType easeType)
        {
            return easeType switch
            {
                EaseType.Linear => t,
                EaseType.EaseInQuad => t * t,
                EaseType.EaseOutQuad => t * (2 - t),
                EaseType.EaseInOutQuad => t < 0.5f ? 2 * t * t : -1 + (4 - 2 * t) * t,
                EaseType.EaseInCubic => t * t * t,
                EaseType.EaseOutCubic => (--t) * t * t + 1,
                EaseType.EaseInOutCubic => t < 0.5f ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1,
                EaseType.EaseInElastic => EaseInElastic(t),
                EaseType.EaseOutElastic => EaseOutElastic(t),
                EaseType.EaseOutBack => EaseOutBack(t),
                EaseType.EaseInOutBack => EaseInOutBack(t),
                _ => t
            };
        }

        private static float EaseOutElastic(float t)
        {
            const float c4 = (2 * Mathf.PI) / 3;
            return t == 0 ? 0 : t == 1 ? 1 : Mathf.Pow(2, -10 * t) * Mathf.Sin((t * 10 - 0.75f) * c4) + 1;
        }

        private static float EaseInElastic(float t)
        {
            const float c4 = (2 * Mathf.PI) / 3;
            return t == 0 ? 0 : t == 1 ? 1 : -Mathf.Pow(2, 10 * t - 10) * Mathf.Sin((t * 10 - 10.75f) * c4);
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1;
            return 1 + c3 * Mathf.Pow(t - 1, 3) + c1 * Mathf.Pow(t - 1, 2);
        }

        private static float EaseInOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c2 = c1 * 1.525f;
            return t < 0.5f
                ? (Mathf.Pow(2 * t, 2) * ((c2 + 1) * 2 * t - c2)) / 2
                : (Mathf.Pow(2 * t - 2, 2) * ((c2 + 1) * (t * 2 - 2) + c2) + 2) / 2;
        }

        // ─────────────────────────────────────────────
        // Scale Animations
        // ─────────────────────────────────────────────

        /// <summary>
        /// Anima la escala de un transform de un valor a otro.
        /// </summary>
        public Coroutine AnimateScale(Transform target, Vector3 from, Vector3 to, float duration,
            EaseType ease = EaseType.EaseOutQuad, Action onComplete = null)
        {
            return StartCoroutine(ScaleCoroutine(target, from, to, duration, ease, onComplete));
        }

        /// <summary>
        /// Efecto de pulso continuo para atraer atención (ideal para botones kids).
        /// </summary>
        public Coroutine StartPulse(Transform target, float minScale, float maxScale, float speed)
        {
            return StartCoroutine(PulseCoroutine(target, minScale, maxScale, speed));
        }

        /// <summary>
        /// Efecto de "pop" al aparecer - escala desde 0 con bounce.
        /// </summary>
        public Coroutine PopIn(Transform target, float duration = 0.4f, Action onComplete = null)
        {
            return StartCoroutine(ScaleCoroutine(target, Vector3.zero, Vector3.one, duration,
                EaseType.EaseOutBack, onComplete));
        }

        /// <summary>
        /// Efecto de "pop" al desaparecer - escala hacia 0.
        /// </summary>
        public Coroutine PopOut(Transform target, float duration = 0.3f, Action onComplete = null)
        {
            return StartCoroutine(ScaleCoroutine(target, target.localScale, Vector3.zero, duration,
                EaseType.EaseInCubic, onComplete));
        }

        /// <summary>
        /// Efecto de botón presionado - escala down y up.
        /// </summary>
        public Coroutine ButtonPress(Transform target, float pressScale = 0.92f, float duration = 0.1f,
            Action onComplete = null)
        {
            return StartCoroutine(ButtonPressCoroutine(target, pressScale, duration, onComplete));
        }

        private IEnumerator ScaleCoroutine(Transform target, Vector3 from, Vector3 to, float duration,
            EaseType ease, Action onComplete)
        {
            if (target == null) yield break;

            target.localScale = from;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float easedT = Ease(t, ease);
                target.localScale = Vector3.LerpUnclamped(from, to, easedT);
                yield return null;
            }

            target.localScale = to;
            onComplete?.Invoke();
        }

        private IEnumerator PulseCoroutine(Transform target, float minScale, float maxScale, float speed)
        {
            if (target == null) yield break;

            Vector3 originalScale = target.localScale;
            float time = 0f;

            while (target != null)
            {
                time += Time.deltaTime * speed;
                float scale = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(time * Mathf.PI * 2) + 1) / 2);
                target.localScale = originalScale * scale;
                yield return null;
            }
        }

        private IEnumerator ButtonPressCoroutine(Transform target, float pressScale, float duration, Action onComplete)
        {
            if (target == null) yield break;

            Vector3 originalScale = target.localScale;
            Vector3 pressedScale = originalScale * pressScale;

            // Press down
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Ease(elapsed / duration, EaseType.EaseOutQuad);
                target.localScale = Vector3.Lerp(originalScale, pressedScale, t);
                yield return null;
            }

            // Release up
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Ease(elapsed / duration, EaseType.EaseOutBack);
                target.localScale = Vector3.Lerp(pressedScale, originalScale, t);
                yield return null;
            }

            target.localScale = originalScale;
            onComplete?.Invoke();
        }

        // ─────────────────────────────────────────────
        // Fade Animations
        // ─────────────────────────────────────────────

        /// <summary>
        /// Fade in de un CanvasGroup.
        /// </summary>
        public Coroutine FadeIn(CanvasGroup canvasGroup, float duration = 0.3f,
            EaseType ease = EaseType.EaseOutQuad, Action onComplete = null)
        {
            return StartCoroutine(FadeCoroutine(canvasGroup, 0f, 1f, duration, ease, onComplete));
        }

        /// <summary>
        /// Fade out de un CanvasGroup.
        /// </summary>
        public Coroutine FadeOut(CanvasGroup canvasGroup, float duration = 0.3f,
            EaseType ease = EaseType.EaseInQuad, Action onComplete = null)
        {
            return StartCoroutine(FadeCoroutine(canvasGroup, 1f, 0f, duration, ease, onComplete));
        }

        /// <summary>
        /// Fade de un CanvasGroup de un valor a otro.
        /// </summary>
        public Coroutine Fade(CanvasGroup canvasGroup, float from, float to, float duration,
            EaseType ease = EaseType.EaseInOutQuad, Action onComplete = null)
        {
            return StartCoroutine(FadeCoroutine(canvasGroup, from, to, duration, ease, onComplete));
        }

        /// <summary>
        /// Fade de un Image.
        /// </summary>
        public Coroutine FadeImage(Image image, float fromAlpha, float toAlpha, float duration,
            EaseType ease = EaseType.EaseInOutQuad, Action onComplete = null)
        {
            return StartCoroutine(FadeImageCoroutine(image, fromAlpha, toAlpha, duration, ease, onComplete));
        }

        private IEnumerator FadeCoroutine(CanvasGroup canvasGroup, float from, float to, float duration,
            EaseType ease, Action onComplete)
        {
            if (canvasGroup == null) yield break;

            canvasGroup.alpha = from;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Ease(Mathf.Clamp01(elapsed / duration), ease);
                canvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            canvasGroup.alpha = to;
            canvasGroup.interactable = to > 0.5f;
            canvasGroup.blocksRaycasts = to > 0.5f;
            onComplete?.Invoke();
        }

        private IEnumerator FadeImageCoroutine(Image image, float fromAlpha, float toAlpha, float duration,
            EaseType ease, Action onComplete)
        {
            if (image == null) yield break;

            Color color = image.color;
            color.a = fromAlpha;
            image.color = color;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Ease(Mathf.Clamp01(elapsed / duration), ease);
                color.a = Mathf.Lerp(fromAlpha, toAlpha, t);
                image.color = color;
                yield return null;
            }

            color.a = toAlpha;
            image.color = color;
            onComplete?.Invoke();
        }

        // ─────────────────────────────────────────────
        // Move Animations
        // ─────────────────────────────────────────────

        /// <summary>
        /// Mueve un RectTransform de una posición a otra.
        /// </summary>
        public Coroutine Move(RectTransform target, Vector2 from, Vector2 to, float duration,
            EaseType ease = EaseType.EaseOutQuad, Action onComplete = null)
        {
            return StartCoroutine(MoveCoroutine(target, from, to, duration, ease, onComplete));
        }

        /// <summary>
        /// Slide in desde fuera de la pantalla.
        /// </summary>
        public Coroutine SlideIn(RectTransform target, SlideDirection direction, float duration = 0.4f,
            Action onComplete = null)
        {
            Vector2 startPos = GetOffscreenPosition(target, direction);
            Vector2 endPos = target.anchoredPosition;
            return StartCoroutine(MoveCoroutine(target, startPos, endPos, duration, EaseType.EaseOutCubic, onComplete));
        }

        /// <summary>
        /// Slide out hacia fuera de la pantalla.
        /// </summary>
        public Coroutine SlideOut(RectTransform target, SlideDirection direction, float duration = 0.3f,
            Action onComplete = null)
        {
            Vector2 startPos = target.anchoredPosition;
            Vector2 endPos = GetOffscreenPosition(target, direction);
            return StartCoroutine(MoveCoroutine(target, startPos, endPos, duration, EaseType.EaseInCubic, onComplete));
        }

        private Vector2 GetOffscreenPosition(RectTransform target, SlideDirection direction)
        {
            Vector2 pos = target.anchoredPosition;
            Rect rect = target.rect;
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            return direction switch
            {
                SlideDirection.Left => new Vector2(-screenWidth - rect.width, pos.y),
                SlideDirection.Right => new Vector2(screenWidth + rect.width, pos.y),
                SlideDirection.Up => new Vector2(pos.x, screenHeight + rect.height),
                SlideDirection.Down => new Vector2(pos.x, -screenHeight - rect.height),
                _ => pos
            };
        }

        private IEnumerator MoveCoroutine(RectTransform target, Vector2 from, Vector2 to, float duration,
            EaseType ease, Action onComplete)
        {
            if (target == null) yield break;

            target.anchoredPosition = from;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Ease(Mathf.Clamp01(elapsed / duration), ease);
                target.anchoredPosition = Vector2.LerpUnclamped(from, to, t);
                yield return null;
            }

            target.anchoredPosition = to;
            onComplete?.Invoke();
        }

        // ─────────────────────────────────────────────
        // Ring Animation (CallingScene)
        // ─────────────────────────────────────────────

        /// <summary>
        /// Crea efecto de ring expandiéndose (para CallingScene).
        /// </summary>
        public Coroutine StartRingEffect(Transform[] rings, float maxScale, float duration, Color ringColor)
        {
            return StartCoroutine(RingEffectCoroutine(rings, maxScale, duration, ringColor));
        }

        private IEnumerator RingEffectCoroutine(Transform[] rings, float maxScale, float duration, Color ringColor)
        {
            if (rings == null || rings.Length == 0) yield break;

            // Configurar color inicial para los rings que tengan Image
            foreach (var ring in rings)
            {
                if (ring != null && ring.TryGetComponent<Image>(out var img))
                {
                    img.color = ringColor;
                }
            }

            float delay = duration / rings.Length;

            while (true)
            {
                for (int i = 0; i < rings.Length; i++)
                {
                    if (rings[i] != null)
                    {
                        StartCoroutine(SingleRingPulse(rings[i], maxScale, duration));
                    }
                    yield return new WaitForSeconds(delay);
                }
            }
        }

        private IEnumerator SingleRingPulse(Transform ring, float maxScale, float duration)
        {
            if (ring == null) yield break;

            Vector3 startScale = Vector3.one;
            Vector3 endScale = Vector3.one * maxScale;

            Image image = ring.GetComponent<Image>();
            Color startColor = image != null ? image.color : Color.white;
            Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

            ring.localScale = startScale;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Ease(elapsed / duration, EaseType.EaseOutQuad);

                ring.localScale = Vector3.Lerp(startScale, endScale, t);

                if (image != null)
                {
                    image.color = Color.Lerp(startColor, endColor, t);
                }

                yield return null;
            }

            // Reset para el siguiente ciclo
            ring.localScale = startScale;
            if (image != null)
            {
                image.color = startColor;
            }
        }

        // ─────────────────────────────────────────────
        // Color Animations
        // ─────────────────────────────────────────────

        /// <summary>
        /// Anima el color de una Image.
        /// </summary>
        public Coroutine AnimateColor(Image image, Color from, Color to, float duration,
            EaseType ease = EaseType.EaseInOutQuad, Action onComplete = null)
        {
            return StartCoroutine(ColorCoroutine(image, from, to, duration, ease, onComplete));
        }

        private IEnumerator ColorCoroutine(Image image, Color from, Color to, float duration,
            EaseType ease, Action onComplete)
        {
            if (image == null) yield break;

            image.color = from;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Ease(Mathf.Clamp01(elapsed / duration), ease);
                image.color = Color.Lerp(from, to, t);
                yield return null;
            }

            image.color = to;
            onComplete?.Invoke();
        }

        // ─────────────────────────────────────────────
        // Shake Animation
        // ─────────────────────────────────────────────

        /// <summary>
        /// Efecto de shake para feedback de error.
        /// </summary>
        public Coroutine Shake(Transform target, float intensity = 10f, float duration = 0.3f,
            Action onComplete = null)
        {
            return StartCoroutine(ShakeCoroutine(target, intensity, duration, onComplete));
        }

        private IEnumerator ShakeCoroutine(Transform target, float intensity, float duration, Action onComplete)
        {
            if (target == null) yield break;

            Vector3 originalPos = target.localPosition;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = 1 - (elapsed / duration);
                float currentIntensity = intensity * progress;

                float offsetX = UnityEngine.Random.Range(-currentIntensity, currentIntensity);
                float offsetY = UnityEngine.Random.Range(-currentIntensity, currentIntensity);

                target.localPosition = originalPos + new Vector3(offsetX, offsetY, 0);
                yield return null;
            }

            target.localPosition = originalPos;
            onComplete?.Invoke();
        }

        // ─────────────────────────────────────────────
        // Utility
        // ─────────────────────────────────────────────

        /// <summary>
        /// Detiene todas las coroutines en un target específico.
        /// </summary>
        public void StopAllAnimations()
        {
            StopAllCoroutines();
        }

        /// <summary>
        /// Crea un delay con callback.
        /// </summary>
        public Coroutine Delay(float seconds, Action callback)
        {
            return StartCoroutine(DelayCoroutine(seconds, callback));
        }

        private IEnumerator DelayCoroutine(float seconds, Action callback)
        {
            yield return new WaitForSeconds(seconds);
            callback?.Invoke();
        }
    }

    public enum SlideDirection
    {
        Left,
        Right,
        Up,
        Down
    }
}
