using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
public class CutoutMaskUI : Image
{
    private Material cachedMaterial;
    private Material cachedSource;
    public override Material materialForRendering
    {
        get
        {
            Material source = base.materialForRendering;
            if (cachedMaterial == null || cachedSource != source)
            {
                DestroyCached();
                cachedMaterial = new Material(source);
                cachedMaterial.SetInt("_StencilComp", (int)CompareFunction.NotEqual);
                cachedSource = source;
            }
            return cachedMaterial;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        DestroyCached();
    }

    private void DestroyCached()
    {
        if (cachedMaterial == null) return;
        if (Application.isPlaying) Destroy(cachedMaterial);
        else DestroyImmediate(cachedMaterial);
        cachedMaterial = null;
    }
}