using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One presentation of the existing relationship; no parallel diplomacy state.
public static class DiplomaticSummary
{
    public static string EnvoyLabel(int country){
        switch(CountryDiplomacy.EnvoyState(country)){
            case CountryDiplomacy.EnvoyAssignment.Resident:return "Envoy present";
            case CountryDiplomacy.EnvoyAssignment.Outbound:return "Envoy travelling";
            case CountryDiplomacy.EnvoyAssignment.Returning:return "Envoy returning";
            default:return "No envoy";
        }
    }
    public static void Draw(Transform parent,int country,Vector2 min,Vector2 max,float size=20,string suffix="",Transform sealSlot=null){
        var row=CampaignHUD.Panel(parent,"Diplomatic standing",min,max);
        row.GetComponent<Image>().color=Color.clear;row.GetComponent<Image>().raycastTarget=false;
        var badge=CampaignHUD.Panel(row.transform,"Court attitude badge",new Vector2(0,.12f),new Vector2(.065f,.88f));
        ImperialTheme.Panel(badge,false);badge.GetComponent<Image>().raycastTarget=false;
        DiplomaticArtwork.DrawAttitude(badge.transform,CountryDiplomacy.Attitude(country).ToString(),new Vector2(.09f,.09f),new Vector2(.91f,.91f));
        string acceptance=IonianDiplomacy.IsCountry(country)?"Private agreements":CountryDiplomacy.FinalChance(country).ToString("0")+"% base chance";
        var text=CampaignHUD.Label(row.transform,CountryDiplomacy.Attitude(country)+" \u00b7 "+acceptance,new Vector2(.08f,0),new Vector2(.65f,1),size);
        Fit(text,size);
        if(!IonianDiplomacy.IsCountry(country)){text.raycastTarget=true;text.gameObject.AddComponent<CampaignChoiceTooltip>().Hint=CountryDiplomacy.ChanceBreakdown(country);}text.gameObject.name="Court attitude text";
        var seal=CampaignHUD.Panel(sealSlot??row.transform,"Envoy standing",sealSlot==null?Vector2.zero:new Vector2(.11f,.11f),sealSlot==null?Vector2.one:new Vector2(.89f,.89f));
        var image=seal.GetComponent<Image>();
        if(sealSlot!=null){
            image.color=Color.clear;
            image=CampaignHUD.Panel(seal.transform,"Envoy scroll",Vector2.one*.06f,Vector2.one*.94f).GetComponent<Image>();
        }
        image.sprite=Resources.Load<Sprite>("UI/Diplomacy/envoy-seal");
        image.type=Image.Type.Simple;
        image.preserveAspect=true;
        image.color=CountryDiplomacy.EnvoyState(country)==CountryDiplomacy.EnvoyAssignment.None
            ? new Color(.54f,.56f,.59f,.78f) : Color.white;
        image.raycastTarget=sealSlot==null;
        if(image.sprite==null){
            image.color=Color.clear;
            var fallback=CampaignHUD.Label(seal.transform,EnvoyLabel(country),Vector2.zero,Vector2.one,16);
            fallback.alignment=TextAlignmentOptions.Center;fallback.enableAutoSizing=true;fallback.fontSizeMin=12;
        }
        seal.AddComponent<CampaignChoiceTooltip>().Hint=CountryDiplomacy.EnvoyStatus(country);
        text.text+=suffix;
        var layout=row.AddComponent<DiplomaticStandingLayout>();
        layout.Badge=badge.GetComponent<RectTransform>();layout.Main=text;
        if(sealSlot==null)layout.Envoy=seal.GetComponent<RectTransform>();

    }
    static void Fit(TMP_Text text,float size){text.alignment=TextAlignmentOptions.MidlineLeft;text.enableWordWrapping=false;text.enableAutoSizing=true;text.fontSizeMax=size;text.fontSizeMin=Mathf.Max(14,size-3);}
}
public sealed class DiplomaticStandingLayout:MonoBehaviour
{
    public RectTransform Badge,Envoy;public TMP_Text Main;
    Vector2 previous;
    void LateUpdate(){
        var bounds=((RectTransform)transform).rect.size;if(bounds==previous||bounds.x<=0)return;previous=bounds;
        float badge=Mathf.Min(34,bounds.y*.8f),gap=8;
        float seal=Envoy==null?0:Mathf.Min(76,bounds.y);
        Place(Badge,0,badge,badge);
        Place(Main.rectTransform,badge+gap,Mathf.Max(1,bounds.x-badge-seal-2*gap),bounds.y);
        if(Envoy!=null)Place(Envoy,bounds.x-seal,seal,seal);
    }
    static void Place(RectTransform rect,float left,float width,float height){rect.anchorMin=rect.anchorMax=new Vector2(0,.5f);rect.pivot=new Vector2(0,.5f);rect.anchoredPosition=new Vector2(left,0);rect.sizeDelta=new Vector2(width,height);}
}
