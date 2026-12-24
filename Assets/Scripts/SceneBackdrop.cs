using UnityEngine;
using UnityEngine.UI;
// Decorative artwork follows the existing campaign phase, never its own calendar.
public class SceneBackdrop:MonoBehaviour {
 float verticalFocus=.5f;
 bool fitInsideFrame;
 bool settingFrameOffsets;
 RectTransform adjacentDesk;
 float subjectRight;
 public static void BesideDesk(GameObject root,Transform desk,float rightEdge){
  var art=root.transform.Find("Scene artwork");
  if(art==null)return;
  var view=art.GetComponent<SceneBackdrop>();
  view.adjacentDesk=(RectTransform)desk;
  view.subjectRight=rightEdge;
  view.Fit();
 }
 public static string Phase(string area)=>area+(VariableSingleton.HasSiegeStarted()?"-war":"-peace");
 public static string ForCouncil(string title){switch(title){case "Diplomacy and Court":return "diplomacy";case "Market":return Phase("market");case "Treasury and Granaries":return "treasury-and-granaries";case "Spies and intelligence":return "intelligence";case "The Imperial Fleet":return Phase("fleet");default:return null;}}
 public static void Apply(GameObject root,string key,float verticalFocus=.5f,bool fitInsideFrame=false){
  var texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/"+key);if(texture==null)return;
  var found=root.transform.Find("Scene artwork");GameObject obj;
  if(found==null){obj=new GameObject("Scene artwork",typeof(RectTransform),typeof(RawImage),typeof(SceneBackdrop));obj.transform.SetParent(root.transform,false);}else obj=found.gameObject;
  obj.GetComponent<SceneBackdrop>().adjacentDesk=null;
  obj.transform.SetAsFirstSibling();var rect=obj.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
  var image=obj.GetComponent<RawImage>();image.texture=texture;image.color=Color.white;image.raycastTarget=false;var view=obj.GetComponent<SceneBackdrop>();view.verticalFocus=Mathf.Clamp01(verticalFocus);view.fitInsideFrame=fitInsideFrame;view.Fit();SceneParticles.Attach(obj,key);
 }
 void OnRectTransformDimensionsChange(){if(!settingFrameOffsets)Fit();}
 void Fit(){
  var image=GetComponent<RawImage>();
  if(image==null||image.texture==null)return;
  var rect=(RectTransform)transform;
  float source=(float)image.texture.width/image.texture.height;
  if(adjacentDesk!=null){
   var size=((RectTransform)rect.parent).rect.size;
   if(size.x<=0 || size.y<=0)return;
   // Fit the painted group from the left edge. Keep enough room for orders.
   float fullWidth=source*size.y/size.x;
   float split=Mathf.Clamp(subjectRight*fullWidth,.40f,.60f);
   settingFrameOffsets=true;
   try {
    rect.anchorMax=new Vector2(split,1);
    adjacentDesk.anchorMin=new Vector2(split,0);
    adjacentDesk.anchorMax=Vector2.one;
    float width=split/fullWidth;
    float height=Mathf.Min(1,1/width);
    image.uvRect=new Rect(0,(1-height)/2,Mathf.Min(width,1),height);
   } finally {settingFrameOffsets=false;}
   return;
  }
  if(fitInsideFrame){
   const float inset=5f;
   var available=((RectTransform)rect.parent).rect.size-Vector2.one*(2*inset);
   if(available.x<=0||available.y<=0)return;
   float height=Mathf.Min(available.y,available.x/source);
   float verticalMargin=inset+(available.y-height)/2;
   var min=new Vector2(inset,verticalMargin);
   var max=new Vector2(-inset-(available.x-height*source),-verticalMargin);
   settingFrameOffsets=true;
   try {
    rect.offsetMin=min;
    rect.offsetMax=max;
   } finally {
    settingFrameOffsets=false;
   }
   image.uvRect=new Rect(0,0,1,1);
   return;
  }
  var r=rect.rect;
  if(r.width<=0||r.height<=0)return;
  float target=r.width/r.height;
  float w=Mathf.Min(1,target/source),h=Mathf.Min(1,source/target);
  image.uvRect=new Rect((1-w)/2,(1-h)*verticalFocus,w,h);
 }
}
