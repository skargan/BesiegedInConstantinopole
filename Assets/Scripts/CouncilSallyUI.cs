using UnityEngine;
public partial class CouncilUI {
 static readonly string[] SallyHints={
  "Strike enemy troops outside the walls. A larger contingent can inflict more losses but risks being cut off.",
  "Harass the Ottoman troops and pull back early to reduce your own cavalry losses.",
  "Burn siege towers or rams. If no engines are present, a successful raid can delay Ottoman operations.",
  "Charge the Ottoman batteries. A successful attack can destroy up to three guns.",
  "Seize food from the Ottoman camp and bring it back to the city.",
  "Break through Mehmed’s escort. Reaching him can end the siege. Leading the charge puts the Emperor at risk."
 };
 void FinishSally(bool ok,string report){
  if(ok&&SallyOut.LastInterception!=null){CampaignHUD.Instance.ShowReport("Cut off from the gates",SallyOut.LastInterception+"\n\n"+report,()=>{CampaignHUD.Instance.DismissReport();Finish(true,report);});CampaignHUD.Instance.MarkConflictReport();}
  else { Finish(ok,report); if(ok)CouncilMusic.Conflict(manager.ActionReportSurface); }
 }

 void SallyOrders(int count=1,bool lead=false){
  Open("Sally out","Choose a cavalry contingent and its objective.");
  ControlSingleton.Instance.ReturnAction=WallSpecialActions;
  LabelCouncilReturn("Wall special actions");
  ControlSingleton.Instance.SuppressHudBack=true;
  body.parent.gameObject.SetActive(false);
  var scrollbar=screen.GetComponentInChildren<UnityEngine.UI.Scrollbar>(true);
  if(scrollbar!=null)scrollbar.gameObject.SetActive(false);
  var art=CampaignHUD.Panel(screen.transform,"Sally artwork",new Vector2(.035f,.11f),new Vector2(.475f,.79f));
  SceneBackdrop.Apply(art,"sally-out",.45f);
  ImperialTheme.Frame(art);
  var orders=CampaignHUD.Panel(screen.transform,"Cavalry orders",new Vector2(.495f,.11f),new Vector2(.965f,.79f));
  ImperialTheme.Panel(orders,false);
  int available=CouncilActions.Int("iCavalry");count=Mathf.Clamp(count,1,Mathf.Max(1,available));
  var summary=CampaignHUD.Label(orders.transform,"Cavalry: "+(available>0?count:0)+" / "+available+"\nCut-off risk: "+SallyOut.CutOffChance(count)+"%",new Vector2(.05f,.83f),new Vector2(.62f,.98f),22);
  summary.enableAutoSizing=true;summary.fontSizeMin=15;summary.fontSizeMax=22;
  CampaignHUD.MakeButton(orders.transform,"−",new Vector2(.65f,.855f),new Vector2(.78f,.96f),()=>SallyOrders(count<=51?1:count-50,lead)).interactable=count>1;
  CampaignHUD.MakeButton(orders.transform,"+",new Vector2(.81f,.855f),new Vector2(.95f,.96f),()=>SallyOrders(Mathf.Min(available,count==1?50:count+50),lead)).interactable=count<available;
  for(int i=0;i<SallyOut.Missions.Length;i++){int mission=i;float top=.81f-i*.11f;var b=CampaignHUD.MakeTurnButton(orders.transform,SallyOut.Missions[i],new Vector2(.05f,top-.095f),new Vector2(.95f,top),()=>{
   if(mission==5){Open("Strike at Mehmed","His position is protected by 15,000 troops. Defeat them to reach him.");ControlSingleton.Instance.ReturnAction=()=>SallyOrders(count,lead);LabelCouncilReturn("Sally out");BodyHeight(240);for(int j=0;j<2;j++){bool personal=j==1;var choice=Row(j,110);CampaignHUD.MakeTurnButton(choice.transform,personal?"Lead the charge personally":"Send the contingent",new Vector2(.03f,.1f),new Vector2(.97f,.9f),()=>{string report;FinishSally(SallyOut.Resolve(count,mission,personal,out report),report);});}}
   else {string report;FinishSally(SallyOut.Resolve(count,mission,false,out report),report);}
  });b.interactable=available>0&&VariableSingleton.HasSiegeStarted()&&!SaveGames.Terminal;CampaignChoiceTooltip.Attach(b,SallyHints[i]);}
  var ramp=CampaignHUD.MakeTurnButton(orders.transform,"Disrupt the siege ramp",new Vector2(.51f,.04f),new Vector2(.95f,.14f),()=>{bool ok=SallyOut.Resolve(count,6,false,out string result);FinishSally(ok,result);});
  ramp.interactable=available>0 && VariableSingleton.HasSiegeStarted() && VariableSingleton.GetFloatVariable("fSiegeRamp")>0;
  var cover=CampaignHUD.MakeButton(orders.transform,"Cover moat recovery",new Vector2(.05f,.04f),new Vector2(.49f,.14f),()=>MoatOrders(count));
  string coverBlock=MoatRecovery.SortieBlock(count);
  cover.interactable=coverBlock==null && available>=count && VariableSingleton.HasSiegeStarted() && MoatRecovery.OuterLine && MoatRecovery.Effectiveness<1 && VariableSingleton.GetFloatVariable("fSiegeRamp")<=0;
  if(coverBlock!=null)CampaignChoiceTooltip.Attach(cover,coverBlock);
 }
}
