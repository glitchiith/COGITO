using UnityEngine;
using TMPro;

/// <summary>
/// Lays this TextMeshProUGUI's characters along a circle, each individually
/// rotated so the whole word visually bends along the arc (radially outward).
/// The circle (radius, spread) is authored right here — either by dragging
/// handles in the Scene view (see TextOnCircleEditor) or editing the fields
/// directly — and re-applies every frame, in AND out of Play mode, so the
/// text always "sticks" to whatever you set the curve to.
///
/// centerAngleDeg is the one value meant to be driven by a script at
/// runtime (e.g. CircleTextHover) — it's "where is the middle of the word
/// right now", so animating it makes the whole (already fully-formed) word
/// travel along the circle, rather than letters appearing one by one.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
public class TextOnCircle : MonoBehaviour
{
    [Header("Curve shape (drag handles in Scene view, or edit here)")]
    public float radius = 300f;
    [Tooltip("0 = auto-fit spread based on character count")]
    public float angleSpread = 0f;
    public float autoDegreesPerChar = 7f;

    [Header("Current state (usually driven by a script like CircleTextHover)")]
    [Tooltip("Degrees, 0 = right, 90 = up, counter-clockwise. Where the MIDDLE of the word currently sits.")]
    public float centerAngleDeg = 90f;
    [Range(0f, 1f)] public float alpha = 1f;

    TextMeshProUGUI _text;

    void OnEnable()
    {
        _text = GetComponent<TextMeshProUGUI>();
        Apply();
    }

    void OnValidate()
    {
        if (_text == null) _text = GetComponent<TextMeshProUGUI>();
        Apply();
    }

    void Update()
    {
        // Runs in Edit mode too (ExecuteAlways) -> dragging the curve in the
        // Scene view or tweaking fields updates the text immediately.
        Apply();
    }

    float EffectiveSpread(int visibleCount)
    {
        return angleSpread > 0f ? angleSpread : visibleCount * autoDegreesPerChar;
    }

    public void Apply()
    {
        if (_text == null) return;
        _text.ForceMeshUpdate(true, true);
        var info = _text.textInfo;
        int count = info.characterCount;
        if (count == 0) return;

        float spread = EffectiveSpread(count);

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

            float charT = count == 1 ? 0.5f : (float)i / (count - 1);
            float angleDeg = centerAngleDeg - spread / 2f + spread * charT;
            float angleRad = angleDeg * Mathf.Deg2Rad;

            Vector3 pos = new Vector3(Mathf.Cos(angleRad) * radius, Mathf.Sin(angleRad) * radius, 0f);

            // Rotate so each letter's "up" points radially outward -> this is
            // what makes the word look bent along the circle. If letters end
            // up mirrored/backwards for your setup, flip the sign here (use +90).
            Quaternion rot = Quaternion.Euler(0, 0, angleDeg - 90f);

            verts[vi + 0] = pos + rot * (bl - origCenter);
            verts[vi + 1] = pos + rot * (tl - origCenter);
            verts[vi + 2] = pos + rot * (tr - origCenter);
            verts[vi + 3] = pos + rot * (br - origCenter);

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
