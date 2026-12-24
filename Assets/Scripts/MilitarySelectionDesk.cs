using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Reuse the scene's existing recruitment callbacks, including serialized setup.
public sealed class MilitarySelectionDesk:MonoBehaviour
{
    static readonly string[] Names={"Infantry","Archers","Cavalry","Varangian Guard","Cannons","Warships"};
    static readonly string[] Keys={"iInfantry","iArchers","iCavalry","iVarangians","iCannons","iShips"};
    Button[] recruitment,upgrades;Transform pane;ManagerUI manager;int selected;
    public static void Apply(GameObject root,ManagerUI owner)
    {
        var view=root.GetComponent<MilitarySelectionDesk>()??root.AddComponent<MilitarySelectionDesk>();view.manager=owner;
        if(view.pane!=null)DestroyImmediate(view.pane.gameObject);
        view.recruitment=root.GetComponentsInChildren<Button>(true).Where(b=>new[]{"Train","Build"}.Contains(b.GetComponentInChildren<TMP_Text>()?.text)).OrderByDescending(b=>b.transform.position.y).ToArray();
        view.upgrades=root.GetComponentsInChildren<Button>(true).Where(b=>b.GetComponentInChildren<TMP_Text>()?.text=="Upgrades").OrderByDescending(b=>b.transform.position.y).ToArray();
        if(view.recruitment.Length!=6)return;
        foreach(Transform child in root.transform)if(child.name!="Scene artwork")child.gameObject.SetActive(false);
        // The legacy prefab has side insets and an extra 130 units of height.
        // Both halves now use the same area below the campaign status strip.
        var area=(RectTransform)root.transform;
        area.anchorMin=Vector2.zero;
        area.anchorMax=new Vector2(1,.88f);
        area.offsetMin=area.offsetMax=Vector2.zero;
        view.pane=CampaignHUD.Panel(area,"Military selection desk",new Vector2(.505f,0),Vector2.one).transform;
        ImperialTheme.Panel(view.pane.gameObject,false);view.selected=-1;view.Draw();
    }
    public static readonly string[] Art={"training-infantry","training-archers","training-cavalry","training-varangians","training-cannons","shipyard"};
    public static void ShowUnit(ManagerUI owner,int unit)
    {
        owner.BringUpTroopsUI();
        var desk=FindObjectsOfType<MilitarySelectionDesk>().FirstOrDefault(d=>d.manager==owner);
        if(desk!=null){desk.selected=Mathf.Clamp(unit,0,4);desk.Draw();}
    }
    void Draw()
    {
        SceneBackdrop.Apply(gameObject,selected<0?"troop-upgrades":Art[selected]);
        if(selected<0)SceneBackdrop.BesideDesk(gameObject,pane,.505f);
        else if(selected==0 || selected==1 || selected==3)FitTrainingGroup(gameObject,pane,selected);
        else ((RectTransform)pane).anchorMin=new Vector2(.505f,0);
        foreach(Transform child in pane){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        Text("MILITARY & RECRUITMENT",.04f,.91f,.96f,.99f,28);
        Text("Unit",.055f,.85f,.47f,.91f,21);
        Text("In service",.50f,.85f,.71f,.91f,21).alignment=TextAlignmentOptions.Center;
        Text("Lethality",.73f,.85f,.94f,.91f,21).alignment=TextAlignmentOptions.Center;
        for(int i=0;i<6;i++){int unit=i;float top=.845f-i*.074f;
            var button=CampaignHUD.MakeButton(pane,Names[i],new Vector2(.04f,top-.065f),new Vector2(.96f,top),()=>{selected=unit;if(unit==5){gameObject.SetActive(false);CouncilUI.For(manager).Shipyard(manager.BringUpTroopsUI);}else Draw();});
            var title=button.GetComponentInChildren<TMP_Text>();
            title.rectTransform.anchorMax=new Vector2(.49f,1);title.alignment=TextAlignmentOptions.MidlineLeft;
            var count=CampaignHUD.Label(button.transform,CouncilActions.Int(Keys[i]).ToString("N0"),new Vector2(.50f,.08f),new Vector2(.73f,.92f),23);count.alignment=TextAlignmentOptions.Center;count.raycastTarget=false;
            var system=FindObjectOfType<AssaultSystem>(true);
            string lethality=i<3?TroopTraining.Lethality(i).ToString("0%"):i==3&&system!=null?system.GuardLethality.ToString("0%"):i==4&&system!=null?system.CannonLethality.ToString("0%"):"—";
            var rating=CampaignHUD.Label(button.transform,lethality,new Vector2(.75f,.08f),new Vector2(.97f,.92f),23);rating.alignment=TextAlignmentOptions.Center;rating.raycastTarget=false;
            if(i==selected){var colours=button.colors;colours.normalColor=new Color(1f,.78f,.36f);button.colors=colours;}
            button.name="Select military unit "+i;
        }
        if(selected<0){
            Text("Available manpower",.055f,.30f,.65f,.39f,24);
            Text(RecruitmentLogistics.AvailableManpower.ToString("N0"),.65f,.30f,.94f,.39f,25).alignment=TextAlignmentOptions.MidlineRight;
            Text("Troops in training",.055f,.20f,.65f,.29f,24);
            Text(RecruitmentLogistics.Queued.ToString("N0"),.65f,.20f,.94f,.29f,25).alignment=TextAlignmentOptions.MidlineRight;
        }else{
            Text(Names[selected],.04f,.29f,.48f,.39f,27);
            Text(TrainingPool.Duration(Keys[selected])+" days",.52f,.29f,.96f,.39f,23).alignment=TextAlignmentOptions.MidlineRight;
            CampaignHUD.MakeButton(pane,selected<4?"Train "+Names[selected]:"Build "+Names[selected],new Vector2(.04f,.18f),new Vector2(.48f,.265f),()=>{gameObject.SetActive(false);CouncilUI.For(manager).RecruitmentOrder(selected,()=>ShowUnit(manager,selected));});
            CampaignHUD.MakeButton(pane,"Upgrades",new Vector2(.52f,.18f),new Vector2(.96f,.265f),()=>{if(upgrades.Length>selected)upgrades[selected].onClick.Invoke();});
        }
        CampaignHUD.MakeButton(pane,"Lethality & unit roles",new Vector2(.04f,.105f),new Vector2(.48f,.17f),()=>CampaignHUD.Instance.ShowReport("Lethality and unit roles",ManagerUI.MilitaryExplanation,()=>CampaignHUD.Instance.DismissReport()));
        CampaignHUD.MakeButton(pane,selected==5?"Fleet management":"Recruitment logistics",new Vector2(.52f,.105f),new Vector2(.96f,.17f),()=>{gameObject.SetActive(false);if(selected==5)CouncilUI.For(manager).Fleet();else CouncilUI.For(manager).Training();});
        CampaignHUD.MakeButton(pane,"Specialists",new Vector2(.04f,.025f),new Vector2(.48f,.095f),()=>{gameObject.SetActive(false);CouncilUI.For(manager).Specialists();});
        CampaignHUD.MakeButton(pane,"Return",new Vector2(.52f,.025f),new Vector2(.96f,.095f),()=>ControlSingleton.Instance.GoBack());
    }
    public static void FitTrainingGroup(GameObject root,Transform desk,int unit)
    {
        // Include the last shield in the line and both sparring Varangians.
        if(unit==0)SceneBackdrop.BesideDesk(root,desk,.60f);
        if(unit==1)SceneBackdrop.BesideDesk(root,desk,.575f);
        if(unit==3)SceneBackdrop.BesideDesk(root,desk,.675f);
    }

    TMP_Text Text(string s,float x,float y,float right,float top,int size){var t=CampaignHUD.Label(pane,s,new Vector2(x,y),new Vector2(right,top),size);t.enableAutoSizing=true;t.fontSizeMin=17;t.fontSizeMax=size;t.alignment=TextAlignmentOptions.MidlineLeft;return t;}
}
