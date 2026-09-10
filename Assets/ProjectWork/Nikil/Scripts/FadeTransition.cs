using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public sealed class FadeTransition : MonoBehaviour
{
    [Header("Fade Defaults")]
    [SerializeField, Min(0f)] private float fadeDuration = 0.5f;
    [SerializeField, Range(0f, 1f)] private float fadeInAlpha = 1f;
    [SerializeField, Range(0f, 1f)] private float fadeOutAlpha = 0f;
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Startup")]
    [SerializeField] private bool fadeOutOnStart;

    public static FadeTransition Instance { get; private set; }
    public bool IsFading => fadeCoroutine != null;

    private CanvasGroup canvasGroup;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (fadeOutOnStart)
            FadeOut();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void FadeIn()
    {
        FadeIn(fadeDuration, fadeInAlpha);
    }

    public void FadeIn(float duration)
    {
        FadeIn(duration, fadeInAlpha);
    }

    public void FadeIn(float duration, float targetAlpha)
    {
        StartFade(targetAlpha, duration);
    }

    public void FadeOut()
    {
        FadeOut(fadeDuration, fadeOutAlpha);
    }

    public void FadeOut(float duration)
    {
        FadeOut(duration, fadeOutAlpha);
    }

    public void FadeOut(float duration, float targetAlpha)
    {
        StartFade(targetAlpha, duration);
    }

    private void StartFade(float targetAlpha, float duration)
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        float clampedTargetAlpha = Mathf.Clamp01(targetAlpha);
        float clampedDuration = Mathf.Max(0f, duration);

        if (clampedDuration <= 0f)
        {
            canvasGroup.alpha = clampedTargetAlpha;
            fadeCoroutine = null;
            return;
        }

        fadeCoroutine = StartCoroutine(FadeRoutine(clampedTargetAlpha, clampedDuration));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        fadeCoroutine = null;
    }
}
