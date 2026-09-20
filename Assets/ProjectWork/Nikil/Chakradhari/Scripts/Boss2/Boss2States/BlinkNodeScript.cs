namespace Nikil.Chakradhari
{
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class BlinkNodeScript : MonoBehaviour
{
    float blinkTime;
    public Renderer ColorRenderer;
    public MaterialPropertyBlock color1;
    public MaterialPropertyBlock color2;
    bool is1 = true;
    void Start()
    {
        ColorRenderer = GetComponent<Renderer>();
        color1 = new MaterialPropertyBlock();
        color2 = new MaterialPropertyBlock();

        ColorRenderer.GetPropertyBlock(color1);
        ColorRenderer.GetPropertyBlock(color2);
        color1.SetColor("_BaseColor", Color.blue);
        color2.SetColor("_BaseColor", Color.red);
        ColorRenderer.SetPropertyBlock(color1);
        //Debug.Log("Color changed");
        //SetNext(1f);
    }
    public void SetNext(float blinkTime)
    {
        this.blinkTime = blinkTime;
        StartCoroutine(StartBlink());
    }
    IEnumerator StartBlink()
    {
        float timer = 0f;
        float blinkTimer  = 0f;
        while (timer < blinkTime)
        {
            timer += Time.deltaTime;
            blinkTimer += Time.deltaTime;
            if(blinkTimer > 0.1f)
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
}
