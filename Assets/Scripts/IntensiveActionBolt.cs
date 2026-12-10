using UnityEngine;
using UnityEngine.UI;

public sealed class IntensiveActionBolt : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect r=rectTransform.rect;
        Vector2[] edge={new Vector2(.84f,1),new Vector2(.08f,.42f),new Vector2(.39f,.42f),
            new Vector2(.12f,0),new Vector2(.94f,.62f),new Vector2(.63f,.62f)};
        foreach(Vector2 p in edge)
            mesh.AddVert(new Vector3(r.xMin+p.x*r.width,r.yMin+p.y*r.height),color,Vector2.zero);
        mesh.AddTriangle(0,1,2);mesh.AddTriangle(0,2,5);
        mesh.AddTriangle(2,4,5);mesh.AddTriangle(2,3,4);
    }
}
