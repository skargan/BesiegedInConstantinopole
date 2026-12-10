using UnityEngine;
using UnityEngine.UI;
// Decorative artwork follows the existing campaign phase, never its own calendar.
public class SceneBackdrop:MonoBehaviour {
 float verticalFocus=.5f;
 bool fitInsideFrame;
 bool settingFrameOffsets;
 public static string Phase(string area)=>area+(VariableSingleton.HasSiegeStarted()?"-war":"-peace");
 public static string ForCouncil(string title){switch(title){case "Diplomacy and Court":return "diplomacy";case "Market":return Phase("market");case "Treasury and Granaries":return "treasury-and-granaries";case "Spies and intelligence":return "intelligence";case "The Imperial Fleet":return Phase("fleet");default:return null;}}
 public static void Apply(GameObject root,string key,float verticalFocus=.5f,bool fitInsideFrame=false){
  var texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/"+key);if(texture==null)return;
  var found=root.transform.Find("Scene artwork");GameObject obj;
  if(found==null){obj=new GameObject("Scene artwork",typeof(RectTransform),typeof(RawImage),typeof(SceneBackdrop));obj.transform.SetParent(root.transform,false);}else obj=found.gameObject;
  obj.transform.SetAsFirstSibling();var rect=obj.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
  var image=obj.GetComponent<RawImage>();image.texture=texture;image.color=Color.white;image.raycastTarget=false;var view=obj.GetComponent<SceneBackdrop>();view.verticalFocus=Mathf.Clamp01(verticalFocus);view.fitInsideFrame=fitInsideFrame;view.Fit();SceneParticles.Attach(obj,key);
 }
 void OnRectTransformDimensionsChange(){if(!settingFrameOffsets)Fit();}
 void Fit(){
  var image=GetComponent<RawImage>();
  if(image==null||image.texture==null)return;
  var rect=(RectTransform)transform;
  float source=(float)image.texture.width/image.texture.height;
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
