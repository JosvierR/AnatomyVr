using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AnatomyAR.UI
{
    /// <summary>
    /// Utility helpers for common UI animations and transitions.
    /// All methods return coroutines so callers can chain them.
    /// </summary>
    public static class UIAnimator
    {
        /// <summary>
        /// Fades a CanvasGroup from its current alpha to the target over duration.
        /// </summary>
        public static IEnumerator FadeCanvasGroup(CanvasGroup group, float targetAlpha, float duration)
        {
            if (group == null) yield break;

            float startAlpha = group.alpha;
            float elapsed    = 0f;

            while (elapsed < duration)
            {
                elapsed     += Time.deltaTime;
                group.alpha  = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            group.alpha = targetAlpha;
            group.interactable    = targetAlpha > 0.5f;
            group.blocksRaycasts  = targetAlpha > 0.5f;
        }

        /// <summary>
        /// Slides a RectTransform from its current position to an offset, relative to start.
        /// </summary>
        public static IEnumerator SlideIn(RectTransform rect, Vector2 fromOffset, float duration)
        {
            if (rect == null) yield break;

            Vector2 endPos   = rect.anchoredPosition;
            Vector2 startPos = endPos + fromOffset;
            float   elapsed  = 0f;

            rect.anchoredPosition = startPos;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t  = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                rect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                yield return null;
            }

            rect.anchoredPosition = endPos;
        }

        /// <summary>
        /// Plays a brief punch scale animation on a Transform.
        /// </summary>
        public static IEnumerator PunchScale(Transform target, float punchScale, float duration)
        {
            if (target == null) yield break;

            Vector3 originalScale = target.localScale;
            Vector3 punchedScale  = originalScale * punchScale;
            float   halfDuration  = duration * 0.5f;
            float   elapsed       = 0f;

            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                target.localScale = Vector3.Lerp(originalScale, punchedScale, elapsed / halfDuration);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                target.localScale = Vector3.Lerp(punchedScale, originalScale, elapsed / halfDuration);
                yield return null;
            }

            target.localScale = originalScale;
        }
    }
}
