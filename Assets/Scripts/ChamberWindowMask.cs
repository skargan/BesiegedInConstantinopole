using UnityEngine;
using UnityEngine.UI;
// Insets keep the moving exterior off the capitals and marble sill.
public sealed class ChamberWindowMask:MaskableGraphic
{
 protected override void OnPopulateMesh(VertexHelper vh){
    vh.Clear();
    Arch(vh,.187f,.393f,.514f,.85f,.081f);
    Arch(vh,.414f,.642f,.514f,.85f,.087f);
    Arch(vh,.664f,.910f,.514f,.85f,.09f);
 }
 void Arch(VertexHelper vh,float l,float r,float bottom,float spring,float rise){int first=vh.currentVertCount;Add(vh,new Vector2((l+r)/2,bottom));Add(vh,new Vector2(l,bottom));for(int i=0;i<=28;i++){float a=Mathf.PI-i*Mathf.PI/28;Add(vh,new Vector2((l+r)/2+Mathf.Cos(a)*(r-l)/2,spring+Mathf.Sin(a)*rise));}Add(vh,new Vector2(r,bottom));int last=vh.currentVertCount-1;for(int i=first+1;i<last;i++)vh.AddTriangle(first,i,i+1);}
 void Add(VertexHelper vh,Vector2 p){var rect=rectTransform.rect;vh.AddVert(new Vector3(rect.xMin+p.x*rect.width,rect.yMin+p.y*rect.height),Color.white,p);}
}
