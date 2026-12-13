using TMPro;
using UnityEngine;

// The council object survives turns. Refresh only when campaign or turn changes, including reloads.
public class CouncilQuoteView : MonoBehaviour
{
    private TMP_Text caption;
    private string shownCampaign;
    private int shownTurn=-1;
    private RectTransform panel;
    private Vector2 standardPanelTop;
    public string QuoteId {get;private set;}
    public static void Attach(TMP_Text text)
    {
        text.gameObject.name="Council quotation";
        text.alignment=TextAlignmentOptions.Center;
        text.enableAutoSizing=true;text.fontSizeMin=18;text.fontSizeMax=22;
        text.overflowMode=TextOverflowModes.Overflow;
        text.lineSpacing=5;text.paragraphSpacing=7;
        var view=text.gameObject.AddComponent<CouncilQuoteView>();
        view.caption=text;
        view.panel=text.transform.parent as RectTransform;
        view.standardPanelTop=view.panel.anchorMax;
        view.Refresh();
    }
    private void OnEnable(){Refresh();}
    private void Update(){Refresh();}
    public void Refresh()
    {
        if(!VariableSingleton.IsInitialized || string.IsNullOrEmpty(SaveGames.CampaignId))return;
        if(caption==null || panel==null)return;
        int turn=VariableSingleton.Turn;string identity=SaveGames.CampaignId;
        if(shownCampaign==identity && shownTurn==turn)return;
        var quote=CouncilQuotations.ForTurn(identity,turn);
        Present(quote);
        QuoteId=quote.id;
        shownCampaign=identity;shownTurn=turn;
    }
    public void Present(CouncilQuotations.Quotation quote)
    {
        var top=standardPanelTop;
        if(quote.text.Length>360)top.y=Mathf.Max(top.y,.43f);
        panel.anchorMax=top;
        caption.text=quote.DisplayText;
    }
}
