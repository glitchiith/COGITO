using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Lays a TextMeshProUGUI's characters out along an elliptical arc, and
/// animates them in from the left (rotating + fading in) on Show(), and
/// out to the right (rotating + fading out) on Hide().
/// Attach to the same GameObject as the TextMeshProUGUI.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class CurvedTextReveal : MonoBehaviour
{
    [Header("Ellipse placement (local space, relative to this object)")]
    public float radiusX = 140f;
    public float radiusY = 45f;
    [Tooltip("-90 = text sits along the top of the ellipse, 90 = bottom")]
    public float centerAngle = -90f;
    public float angleSpread = 70f;

    [Header("Hidden poses")]
    public float entryOffsetX = -180f;
    public float entryRotation = -35f;
    public float exitOffsetX = 180f;
    public float exitRotation = 35f;

    [Header("Timing")]
    public float duration = 0.45f;
    public AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [Range(0f, 0.9f)] public float perCharacterStagger = 0.35f;

    enum Mode { Entering, Exiting }
    Mode _mode = Mode.Entering;

    TextMeshProUGUI _text;
    Coroutine _routine;
    float _progress; // 0 = hidden, 1 = fully on the curve

    void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
        Apply(0f);
    }

    public void Show()
    {
        _mode = Mode.Entering;
        Restart(1f);
    }

    public void Hide()
    {
        _mode = Mode.Exiting;
        Restart(0f);
    }

    void Restart(float target)
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(Animate(target));
    }

    IEnumerator Animate(float target)
    {
        float start = _progress;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Clamp01(t / duration);
            Apply(Mathf.Lerp(start, target, ease.Evaluate(lerp)));
            yield return null;
        }
        Apply(target);
    }

    void Apply(float progress)
    {
        _progress = progress;
        _text.ForceMeshUpdate(true, true); // reset to normal straight-line layout each call
        var info = _text.textInfo;
        int count = info.characterCount;
        if (count == 0) return;

        float hiddenOffsetX = _mode == Mode.Entering ? entryOffsetX : exitOffsetX;
        float hiddenRotation = _mode == Mode.Entering ? entryRotation : exitRotation;

        for (int i = 0; i < count; i++)
        {
            var ci = info.characterInfo[i];
            if (!ci.isVisible) continue;

            int mat = ci.materialReferenceIndex;
            int vi = ci.vertexIndex;
            var verts = info.meshInfo[mat].vertices;
            var colors = info.meshInfo[mat].colors32;

            Vector3 bl = verts[vi + 0], tl = verts[vi + 1], tr = verts[vi + 2], br = verts[vi + 3];
            Vector3 origCenter = (bl + tl + tr + br) / 4f;

            // Target position on the ellipse
            float charT = count == 1 ? 0.5f : (float)i / (count - 1);
            float angleDeg = centerAngle - angleSpread / 2f + angleSpread * charT;
            float angleRad = angleDeg * Mathf.Deg2Rad;
            Vector3 curveCenter = new Vector3(Mathf.Cos(angleRad) * radiusX, Mathf.Sin(angleRad) * radiusY, 0f);

            Vector3 hiddenCenter = curveCenter + new Vector3(hiddenOffsetX, 0f, 0f);

            // Stagger so letters cascade instead of moving as one rigid block
            float charStart = charT * perCharacterStagger;
            float charProgress = Mathf.InverseLerp(charStart, charStart + (1f - perCharacterStagger), progress);
            charProgress = Mathf.Clamp01(charProgress);

            Vector3 currentCenter = Vector3.Lerp(hiddenCenter, curveCenter, charProgress);
            float currentRot = Mathf.Lerp(hiddenRotation, 0f, charProgress);
            float alpha = charProgress;

            Quaternion rot = Quaternion.Euler(0, 0, currentRot);
            verts[vi + 0] = currentCenter + rot * (bl - origCenter);
            verts[vi + 1] = currentCenter + rot * (tl - origCenter);
            verts[vi + 2] = currentCenter + rot * (tr - origCenter);
            verts[vi + 3] = currentCenter + rot * (br - origCenter);

            byte a = (byte)(alpha * 255f);
            colors[vi + 0].a = a; colors[vi + 1].a = a; colors[vi + 2].a = a; colors[vi + 3].a = a;
        }

        for (int m = 0; m < info.meshInfo.Length; m++)
        {
            info.meshInfo[m].mesh.vertices = info.meshInfo[m].vertices;
            info.meshInfo[m].mesh.colors32 = info.meshInfo[m].colors32;
            _text.UpdateGeometry(info.meshInfo[m].mesh, m);
        }
    }
}
