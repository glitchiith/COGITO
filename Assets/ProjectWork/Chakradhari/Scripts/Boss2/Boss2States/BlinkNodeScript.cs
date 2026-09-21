using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class BlinkNodeScript : MonoBehaviour
{
    float blinkTime;
    public int switchMultiplier = 10;
    float switchTime = 0.5f;
    public Renderer ColorRenderer;
    MaterialPropertyBlock color1;
    MaterialPropertyBlock color2;
    public Color colorOf1;
    public Color colorOf2;
    bool is1 = true;
    void Awake()
    {
        ColorRenderer = GetComponent<Renderer>();

    }
    void Start()
    {
        color1 = new MaterialPropertyBlock();
        color2 = new MaterialPropertyBlock();

        ColorRenderer.GetPropertyBlock(color1);
        ColorRenderer.GetPropertyBlock(color2);
        color1.SetColor("_BaseColor", colorOf1);
        color2.SetColor("_BaseColor", colorOf2);
        ColorRenderer.SetPropertyBlock(color1);
        //Debug.Log("Color changed");
        //SetNext(1f);
    }
    public void SetNext(float blinkTime)
    {
        this.blinkTime = blinkTime;
        this.switchTime = blinkTime / switchMultiplier;
        StartCoroutine(StartBlink());
    }
    IEnumerator StartBlink()
    {
        float timer = 0f;
        float blinkTimer = 0f;
        while (timer < blinkTime)
        {
            timer += Time.deltaTime;
            blinkTimer += Time.deltaTime;
            if (blinkTimer > switchTime)
            {
                blinkTimer = 0;
                if (is1)
                {
                    ColorRenderer.SetPropertyBlock(color2);
                }
                else
                {
                    ColorRenderer.SetPropertyBlock(color1);
                }
                is1 = !is1;
            }
            yield return null;
        }
        ColorRenderer.SetPropertyBlock(color2);
        yield break;
    }
    public void SetNormal()
    {
        ColorRenderer.SetPropertyBlock(color1);
    }
    public Vector3 GetPos()
    {
        return transform.position;
    }
}
