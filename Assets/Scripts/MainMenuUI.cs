using System.Collections;

using System.Collections.Generic;

using UnityEngine;

using UnityEngine.SceneManagement;

public class MainMenuUI : UIWindowFam

{

    [SerializeField] GameObject optionsDialogue;

    [SerializeField] GameObject loadDialogue;



    private void Start()
    {
        SaveGames.ImportLegacy();
        var font=ImperialTheme.Font;
        foreach(var title in transform.root.GetComponentsInChildren<TMPro.TMP_Text>(true)) if(title.text.ToUpperInvariant().Contains("BESIEGED IN CONSTANTINOPLE") || title.text == GameIdentity.Title) title.gameObject.SetActive(false);
        // Keep the menu above full-canvas artwork; its original scene parent is nested.
        transform.SetParent(transform.root, false);
        LaunchMenuArtwork.Apply(transform.root);
        var shade=CampaignHUD.Panel(transform.root,"Menu shade",Vector2.zero,Vector2.one);shade.GetComponent<UnityEngine.UI.Image>().color=new Color(.06f,.025f,.04f,.42f);shade.GetComponent<UnityEngine.UI.Image>().raycastTarget=false;
        transform.SetAsLastSibling();
        var bounds=GetComponent<RectTransform>();bounds.anchorMin=new Vector2(.57f,.06f);bounds.anchorMax=new Vector2(.95f,.94f);bounds.offsetMin=bounds.offsetMax=Vector2.zero;
        var panel=GetComponent<UnityEngine.UI.Image>();if(panel!=null){ImperialTheme.Panel(gameObject);}
        var border=gameObject.AddComponent<UnityEngine.UI.Outline>();border.effectColor=new Color(.64f,.49f,.25f);border.effectDistance=new Vector2(2,-2);
        var heading=CampaignHUD.Label(transform,GameIdentity.MenuTitle,new Vector2(.04f,.76f),new Vector2(.96f,.97f),47);heading.font=font;heading.alignment=TMPro.TextAlignmentOptions.Center;heading.characterSpacing=2;
        var subtitle=CampaignHUD.Explanation(transform,"A City. An Empire. A last stand.",new Vector2(.06f,.70f),new Vector2(.94f,.77f),23);subtitle.font=font;subtitle.alignment=TMPro.TextAlignmentOptions.Center;
        var rule=CampaignHUD.Panel(transform,"Gold rule",new Vector2(.15f,.695f),new Vector2(.85f,.697f));rule.GetComponent<UnityEngine.UI.Image>().color=new Color(.64f,.49f,.25f);
        var original=GetComponentsInChildren<UnityEngine.UI.Button>(true);
        var achievement=CampaignHUD.MakeButton(transform,"Achievements",Vector2.zero,Vector2.one,()=>Achievements.Show(transform.root));
        var settingsButton=CampaignHUD.MakeButton(transform,"Settings",Vector2.zero,Vector2.one,()=>AudioSettingsUI.Show(transform.root));
        var archives=CampaignHUD.MakeButton(transform,"Saved campaigns",Vector2.zero,Vector2.one,()=>SaveMenu.Show(transform.root));
        var ordered=new System.Collections.Generic.List<UnityEngine.UI.Button>();foreach(var item in original)if(item.transform.parent==transform)ordered.Add(item);
        ordered.Insert(Mathf.Min(2,ordered.Count),archives);ordered.Insert(Mathf.Max(0,ordered.Count-1),achievement);ordered.Insert(Mathf.Max(0,ordered.Count-1),settingsButton);
        ordered.Insert(Mathf.Max(0,ordered.Count-1),CampaignHUD.MakeButton(transform,"Credits",Vector2.zero,Vector2.one,()=>ShowCredits(transform.root)));
        for(int i=0;i<ordered.Count;i++) {
            var button=ordered[i];float step=.56f/Mathf.Max(1,ordered.Count);float top=.66f-i*step;var rect=button.GetComponent<RectTransform>();rect.anchorMin=new Vector2(.09f,top-step*.80f);rect.anchorMax=new Vector2(.91f,top);rect.offsetMin=rect.offsetMax=Vector2.zero;
            var background=button.GetComponent<UnityEngine.UI.Image>();if(background!=null){ImperialTheme.Button(button);}
            var outline=button.GetComponent<UnityEngine.UI.Outline>()??button.gameObject.AddComponent<UnityEngine.UI.Outline>();outline.effectColor=new Color(.64f,.49f,.25f,.8f);outline.effectDistance=new Vector2(1,-1);
            var caption=button.GetComponentInChildren<TMPro.TMP_Text>();if(caption!=null){caption.font=font;caption.fontSize=30;caption.enableAutoSizing=true;caption.fontSizeMin=21;caption.fontSizeMax=30;caption.fontStyle=TMPro.FontStyles.Normal;caption.alignment=TMPro.TextAlignmentOptions.Center;caption.enableWordWrapping=false;caption.characterSpacing=0;caption.wordSpacing=0;caption.margin=new Vector4(8,2,8,2);caption.color=new Color(.94f,.88f,.73f);
                var labelRect=caption.rectTransform;labelRect.anchorMin=Vector2.zero;labelRect.anchorMax=Vector2.one;labelRect.offsetMin=labelRect.offsetMax=Vector2.zero;}
            if(button.name=="ButtonContinue")button.interactable=VariableSingleton.HasSave();
        }
        var version=CampaignHUD.Label(transform,CouncilUI.BuildLabel,new Vector2(.06f,.025f),new Vector2(.94f,.08f),17);version.alignment=TMPro.TextAlignmentOptions.Center;
    }

    public void QuickStart(){SaveMenu.StartAtSiege(transform.root);}

    internal static void ShowCredits(Transform parent)
    {
        var page=CampaignHUD.Panel(parent,"Credits",Vector2.zero,Vector2.one);
        ImperialTheme.Panel(page);
        CouncilMusic.Finale(page);
        var title=CampaignHUD.Label(page.transform,GameIdentity.Title,new Vector2(.06f,.78f),new Vector2(.94f,.92f),42);
        title.alignment=TMPro.TextAlignmentOptions.Center;
        var names=CampaignHUD.Label(page.transform,
            "Soundtrack\n\nThe Last Ison\nThe Unbroken Tread\nChaire\nThe Walls Answer\nA Thousand Daggers in the Night\nKyrie Eleison\n\nDiscovery sound artists\nqubodup · erxer1 · spookymodem · Brandon75689\nTinyWorlds · Zodik · Michael Klier · Jesús Lastra",
            new Vector2(.08f,.19f),new Vector2(.92f,.77f),25);
        names.alignment=TMPro.TextAlignmentOptions.Center;
        ImperialTheme.Button(CampaignHUD.MakeButton(page.transform,"Back",new Vector2(.35f,.06f),new Vector2(.65f,.14f),()=>Destroy(page)));
    }

    public void NewGame(){if(SaveGames.Automated){SaveMenu.StartCampaign(false);return;}SaveMenu.NewCampaign(transform.root);}

    public void Load()

    {

        if (!VariableSingleton.HasSave()) return;

        VariableSingleton.ContinueRequested = true;

        SceneManager.LoadScene("Continue Game");

    }



    public void Options()

    {

        CampaignGuide.Show(transform.root);

    }

    

    public void Quit()

    {

        Application.Quit();

    }

}

