using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// All desk geometry uses the source painting's top-left coordinate system.
public class CouncilArtwork : RawImage, ICanvasRaycastFilter
{
    static readonly Dictionary<string,Texture2D> cache=new Dictionary<string,Texture2D>();
    public static Texture2D Load(string id)
    {
        if(cache.TryGetValue(id,out var t)&&t)return t;
        var file=Path.Combine(Application.streamingAssetsPath,"Council",id+".png");
        if(!File.Exists(file))return null;
        t=new Texture2D(2,2,TextureFormat.RGBA32,true){name=id,wrapMode=TextureWrapMode.Clamp};
        if(!t.LoadImage(File.ReadAllBytes(file),id!="Visitors")){Destroy(t);return null;}
        return cache[id]=t;
    }
    public const float W=1341,H=1173;
    public Vector2[] path;
    public bool lit;
    public int visitor=-1;
    public bool chart;
    public Vector2[] skyline;

    // Top outline in source pixels, traced left to right. Bottom is hidden at the sill.
    void DrawFortification(VertexHelper h){
        var r=rectTransform.rect;
        foreach(var p in skyline){
            float x=r.xMin+r.width*(p.x-249)/269;
            h.AddVert(new Vector2(x,r.yMax-r.height*(p.y-350)/221),color,new Vector2(p.x/W,1-p.y/H));
            h.AddVert(new Vector2(x,r.yMin),color,new Vector2(p.x/W,1-571/H));
        }
        for(int i=2;i<h.currentVertCount;i+=2){
            h.AddTriangle(i-2,i,i+1);
            h.AddTriangle(i-2,i+1,i-1);
        }
    }
    public int days,damage,blockade,line;
    public bool tower,ram;
    public float ramp;
    public float X,Y;
    const float Width=370,Height=555;
    static readonly Color Ink=new Color(.29f,.08f,.025f,.94f);
    static readonly Color Leaf=new Color(1,.79f,.29f,.96f);
    // Giustiniani looks back towards the threatened wall from the opposite arch.
    float VisitorU(float fraction)=>(visitor+(visitor==0?1-fraction:fraction))/3;
    public bool IsRaycastLocationValid(Vector2 screen,Camera cam)
    {
        if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,screen,cam,out var pt))return false;
        var r=rectTransform.rect;
        float x=(pt.x-r.xMin)*W/r.width,y=(r.yMax-pt.y)*H/r.height;
        if(visitor>=0){
            if(x<X||x>X+Width||y<Y||y>Bottom(x))return false;
            return ((Texture2D)texture).GetPixelBilinear(VisitorU((x-X)/Width),1-(y-Y)/Height).a>.35f;
        }
        if(path==null)return false;
        bool inside=false;
        for(int i=0,j=path.Length-1;i<path.Length;j=i++){
            var a=path[i];var b=path[j];
            if((a.y>y)!=(b.y>y)&&x<(b.x-a.x)*(y-a.y)/(b.y-a.y)+a.x)inside=!inside;
        }
        return inside;
    }
    float Bottom(float x)
    {
        // Clip the adviser behind the table, coffer lid and candlesticks.
        float y=687;
        if(x<222)y=513;
        else if(x>=254&&x<289)y=678-2*(x-254);
        else if(x>=289&&x<437)y=608-.06f*(x-289);
        else if(x>=437&&x<495)y=675+.22f*(x-437);
        return Mathf.Min(y,Y+Height);
    }
    void Vertex(VertexHelper h,Vector2 p,Color tint,Vector2 uv){
        if(chart)p+=new Vector2(18,49);
        var r=rectTransform.rect;
        h.AddVert(new Vector2(r.xMin+p.x*r.width/W,r.yMax-p.y*r.height/H),tint,uv);
    }
    void Quad(VertexHelper h,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint,Rect uv=default){
        int n=h.currentVertCount;
        Vertex(h,a,tint,new Vector2(uv.xMin,uv.yMax));Vertex(h,b,tint,uv.max);
        Vertex(h,c,tint,new Vector2(uv.xMax,uv.yMin));Vertex(h,d,tint,uv.min);
        h.AddTriangle(n,n+1,n+2);h.AddTriangle(n,n+2,n+3);
    }
    void Stroke(VertexHelper h,Vector2 a,Vector2 b,float width,Color tint){
        var v=Vector2.Perpendicular(b-a).normalized*(width*.5f);
        Quad(h,a-v,b-v,b+v,a+v,tint);
    }
    void Pavilion(VertexHelper h,float x,float y){
        var p=new Vector2(x,y);
        Stroke(h,p,p+new Vector2(0,-31),2,Ink);
        Quad(h,p+new Vector2(0,-31),p+new Vector2(14,-28),p+new Vector2(0,-24),p+new Vector2(0,-24),Color.red);
        Quad(h,p+new Vector2(-17,0),p+new Vector2(0,-20),p+new Vector2(17,0),p+new Vector2(0,6),new Color(.72f,.08f,.035f));
        Stroke(h,p+new Vector2(-17,0),p+new Vector2(0,-20),2,Leaf);
        Stroke(h,p+new Vector2(0,-16),p+new Vector2(0,4),2,Leaf);
        Stroke(h,p+new Vector2(0,6),p+new Vector2(17,0),2,Ink);
    }
    void DrawChart(VertexHelper h){
        Pavilion(h,526,797);Pavilion(h,586,765);Pavilion(h,653,746);
        for(int i=0;i<Mathf.Min(28,1+days/3);i++){
            var p=new Vector2(488+i%7*9,752+i/7*8-i%7);
            Stroke(h,p,p+new Vector2(5,-4-i%3),2,Ink);
            Stroke(h,p+new Vector2(5,-4-i%3),p+new Vector2(8,0),1.5f,Ink);
        }
        for(int i=0;i<Mathf.Min(15,damage/5);i++){
            var p=new Vector2(594+i*10,813-i*6);
            Stroke(h,p,p+new Vector2(8,-12),3,Ink);
            Stroke(h,p+new Vector2(8,0),p+new Vector2(0,-10),2,Ink);
        }
        for(int i=0;i<10;i++){
            var p=new Vector2(616+line*7+i*14,822-i*8);
            Stroke(h,p,p+new Vector2(11,-6),4,Leaf);
            if(i<ramp*10)Stroke(h,p-Vector2.one*22,p-Vector2.one*11,4,Ink);
        }
        if(tower)Pavilion(h,566,824);
        if(ram)Pavilion(h,608,780);
        for(int i=0;i<(blockade==100?8:blockade==75?4:2);i++){
            var p=new Vector2(763+33*i,897-10*i);
            Stroke(h,p,p+new Vector2(21,-5),5,Ink);
            Stroke(h,p+new Vector2(9,-3),p+new Vector2(9,-20),2,Leaf);
            Quad(h,p+new Vector2(11,-20),p+new Vector2(20,-8),p+new Vector2(11,-6),p+new Vector2(11,-6),new Color(.93f,.18f,.05f));
            if(blockade==100)Stroke(h,p+new Vector2(-7,7),p+new Vector2(26,-3),3,new Color(.89f,.21f,.04f));
        }
    }
    protected override void OnPopulateMesh(VertexHelper h){
        h.Clear();
        if(skyline!=null){DrawFortification(h);return;}
        if(chart){DrawChart(h);return;}
        if(visitor>=0){
            for(int i=0;i<Width;i++){
                float x=X+i,b=Bottom(x);
                Quad(h,new Vector2(x,Y),new Vector2(x+1,Y),new Vector2(x+1,b),new Vector2(x,b),color,
                    new Rect(VisitorU(i/Width),1-(b-Y)/Height,(visitor==0?-1f:1f)/(Width*3),(b-Y)/Height));
            }
            return;
        }
        if(path==null)return;
        if(texture!=null)Quad(h,path[0],path[1],path[2],path[3],color,uvRect);
        else Quad(h,path[0],path[1],path[2],path[3],Color.clear);
        if(lit)for(int i=0;i<path.Length;i++)
            Stroke(h,path[i],path[(i+1)%path.Length],3,Leaf);
    }
}
