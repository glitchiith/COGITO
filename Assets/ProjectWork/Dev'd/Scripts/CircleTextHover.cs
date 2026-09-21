using UnityEngine;
using System.Collections;

/// <summary>
/// Animates TextOnCircle's centerAngleDeg + alpha so the (already fully
/// formed) word travels along the circle: starts off at startAngle
/// (invisible), travels to restAngle (fully visible, "leveled") while
/// hovered, and on un-hover continues travelling on to endAngle while
/// fading out. Re-hovering mid-exit smoothly reverses from wherever it
/// currently is, no snapping.
/// </summary>
[RequireComponent(typeof(TextOnCircle))]
public class CircleTextHover : MonoBehaviour
{
    [Header("Degrees along the circle (0 = right, 90 = up, CCW)")]
    public float startAngle = 45f;
    public float restAngle = 90f;
    public float endAngle = 135f;
    public float SizeMultiplier = 2.0f;
    private Vector2 _originalSizeDelta;
    [Header("Timing")]
    public float enterDuration = 0.6f;
    public float exitDuration = 0.6f;
    public AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public RectTransform star;
    TextOnCircle _path;
    Coroutine _routine;

    void Awake()
    {
        _originalSizeDelta = star.sizeDelta;
        _path = GetComponent<TextOnCircle>();
        _path.centerAngleDeg = startAngle;
        _path.alpha = 0f;
    }

    public void Show()
    {
        // Only snap back to the entry side if the word is fully hidden
        // (i.e. a previous exit actually finished) -- otherwise, if we're
        // interrupting a still-visible exit, just reverse smoothly from
        // wherever it currently is.
        if (_path.alpha <= 0.001f)
        {
            _path.centerAngleDeg = startAngle;
        }
        Retarget(restAngle, 1f, enterDuration, SizeMultiplier * _originalSizeDelta);
    }

    public void Hide() => Retarget(endAngle, 0f, exitDuration, _originalSizeDelta);

    void Retarget(float targetAngle, float targetAlpha, float duration, Vector2 targetSizeDelta)
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(Tween(targetAngle, targetAlpha, duration, targetSizeDelta));
    }

    IEnumerator Tween(float targetAngle, float targetAlpha, float duration, Vector2 targetSizeDelta)
    {
        float startA = _path.centerAngleDeg;
        float startAl = _path.alpha;
        Vector2 restSizeDelta = star.sizeDelta;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = ease.Evaluate(Mathf.Clamp01(t / duration));
            _path.centerAngleDeg = Mathf.LerpAngle(startA, targetAngle, lerp);
            _path.alpha = Mathf.Lerp(startAl, targetAlpha, lerp);
            star.sizeDelta = Vector2.Lerp(restSizeDelta, targetSizeDelta, lerp);
            yield return null;
        }
        _path.centerAngleDeg = targetAngle;
        _path.alpha = targetAlpha;
    }
}