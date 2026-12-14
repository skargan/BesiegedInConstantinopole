using UnityEngine;
using UnityEngine.UI;

// Carved-ivory emblems; retain vector fallbacks when an asset is unavailable.
[RequireComponent(typeof(CanvasRenderer))]
public class FocusIcon : MaskableGraphic
{
    [SerializeField, UnityEngine.Serialization.FormerlySerializedAs("Focus")] int focus;
    public int Focus { get=>focus; set { if(focus==value)return; focus=value; SetVerticesDirty(); SetMaterialDirty(); } }
    public static readonly string[] Names = { "Fortifications and Artillery", "Mobilisation", "War Economy", "Faith and Unity", "Diplomacy and Spycraft" };
    public static readonly string[] Descriptions = {
        "Opens engineering and artillery options in events, helping you strengthen the defences and disrupt Ottoman preparations. Enables night work at the moat.",
        "Opens recruitment options in events, letting you bring more men into service and raise larger contingents.",
        "Opens financial and supply options in events, giving you more ways to raise money and manage shortages.",
        "Opens religious responses in events, drawing on the clergy's influence to steady the City and sustain support.",
        "Improves aid negotiations and opens covert options in events, from recruiting agents to screening suspect volunteers."
    };
    public static readonly Color[] Colours = { new Color(.64f,.76f,.81f), new Color(.79f,.57f,.49f), new Color(.84f,.72f,.43f), new Color(.75f,.68f,.85f), new Color(.51f,.75f,.65f) };
    static Texture2D ivory,fortifications,mobilisation;
    public override Texture mainTexture {
        get {
            const string root="UI/MidnightMosaic/";
            if(Focus==0){
                if(!fortifications)fortifications=Resources.Load<Texture2D>(root+"focus-fortifications");
                if(fortifications)return fortifications;
            }
            if(Focus==1){
                if(!mobilisation)mobilisation=Resources.Load<Texture2D>(root+"focus-mobilisation");
                if(mobilisation)return mobilisation;
            }
            if(!ivory)ivory=Resources.Load<Texture2D>(root+"ivory-focus");
            return ivory!=null?ivory:base.mainTexture;
        }
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        var texture=mainTexture;
        if(texture!=null && (texture==fortifications || texture==mobilisation)){
            var rect=rectTransform.rect;
            float half=Mathf.Min(rect.width,rect.height)*.5f;
            Vector2 centre=rect.center;
            vh.AddVert(centre+new Vector2(-half,-half),Color.white,Vector2.zero);
            vh.AddVert(centre+new Vector2(half,-half),Color.white,Vector2.right);
            vh.AddVert(centre+new Vector2(half,half),Color.white,Vector2.one);
            vh.AddVert(centre+new Vector2(-half,half),Color.white,Vector2.up);
            vh.AddTriangle(0,1,2);vh.AddTriangle(0,2,3);return;
        }
        if(texture==ivory && ivory!=null) {
            // Measured gutters on the 2172 x 724 ivory sheet. Keep the original aspect ratio.
            int[] edges={0,453,878,1282,1730,2172};
            int[] cells={4,1,0,3,2};int cell=cells[Mathf.Clamp(Focus,0,4)];
            var r=rectTransform.rect;float size=Mathf.Min(r.width,r.height);var c=r.center;
            float u=edges[cell]/2172f,uu=edges[cell+1]/2172f;
            float width=size*(uu-u)*3f/.66f;
            vh.AddVert(c+new Vector2(-width/2,-size/2),Color.white,new Vector2(u,.18f));
            vh.AddVert(c+new Vector2(width/2,-size/2),Color.white,new Vector2(uu,.18f));
            vh.AddVert(c+new Vector2(width/2,size/2),Color.white,new Vector2(uu,.84f));
            vh.AddVert(c+new Vector2(-width/2,size/2),Color.white,new Vector2(u,.84f));
            vh.AddTriangle(0,1,2);vh.AddTriangle(0,2,3);return;
        }
        switch (Focus)
        {
            case 0: // Battlement
                Box(vh,.16f,.15f,.84f,.68f); Box(vh,.16f,.68f,.3f,.86f); Box(vh,.43f,.68f,.57f,.86f); Box(vh,.7f,.68f,.84f,.86f); break;
            case 1: // Spear and shield
                Polygon(vh,new Vector2(.18f,.72f),new Vector2(.66f,.72f),new Vector2(.64f,.34f),new Vector2(.42f,.14f),new Vector2(.2f,.34f));
                Box(vh,.77f,.14f,.82f,.76f); Polygon(vh,new Vector2(.7f,.75f),new Vector2(.9f,.75f),new Vector2(.8f,.94f)); break;
            case 2: // Coin
                var pts=new Vector2[20]; for(int i=0;i<20;i++){float a=i*Mathf.PI/10;pts[i]=new Vector2(.5f+Mathf.Cos(a)*.36f,.5f+Mathf.Sin(a)*.36f);} Polygon(vh,pts); break;
            case 3: // Cross
                Box(vh,.43f,.12f,.57f,.9f); Box(vh,.2f,.56f,.8f,.7f); break;
            default: // Sealed letter
                Box(vh,.1f,.23f,.9f,.72f); Polygon(vh,new Vector2(.12f,.77f),new Vector2(.88f,.77f),new Vector2(.5f,.98f)); break;
        }
    }
    private void Box(VertexHelper vh,float x,float y,float xx,float yy) { Polygon(vh,new Vector2(x,y),new Vector2(xx,y),new Vector2(xx,yy),new Vector2(x,yy)); }
    private void Polygon(VertexHelper vh,params Vector2[] points)
    {
        int start=vh.currentVertCount; var rect=rectTransform.rect;
        foreach(var p in points) vh.AddVert(new Vector3(rect.x+p.x*rect.width,rect.y+p.y*rect.height),Colours[Mathf.Clamp(Focus,0,4)],Vector2.zero);
        for(int i=1;i<points.Length-1;i++) vh.AddTriangle(start,start+i,start+i+1);
    }
}
