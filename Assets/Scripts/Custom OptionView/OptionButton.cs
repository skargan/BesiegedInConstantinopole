using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System;
using System.Linq;
using System.Text.RegularExpressions;


namespace Yarn.Unity
{
    public class OptionButton : UnityEngine.UI.Selectable, ISubmitHandler, IPointerClickHandler, IPointerEnterHandler
    {
        [SerializeField] TextMeshProUGUI text;
        [SerializeField] bool showCharacterName = false;

        public Action<DialogueOption> OnOptionSelected;
        public MarkupPalette palette;

        DialogueOption _option;

        bool hasSubmittedOptionSelection = false;
        string selectedOrder;
        static Material choiceInk;

        static Material ChoiceInk(TMP_FontAsset font)
        {
            if (choiceInk != null) return choiceInk;
            choiceInk = new Material(font.material) { name = "Event choice ink", hideFlags = HideFlags.HideAndDontSave };
            choiceInk.SetFloat(ShaderUtilities.ID_FaceDilate,.065f);
            choiceInk.EnableKeyword("UNDERLAY_ON");
            choiceInk.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(.015f, .022f, .035f, .85f));
            choiceInk.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, .12f);
            choiceInk.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -.28f);
            choiceInk.SetFloat(ShaderUtilities.ID_UnderlaySoftness, .12f);
            return choiceInk;
        }

        public DialogueOption Option
        {
            get => _option;

            set
            {
                _option = value;

                hasSubmittedOptionSelection = false;

                // When we're given an Option, use its text and update our
                // interactibility.
                Markup.MarkupParseResult line;
                // Options are complete sentences. A colon in a cost or warning is not a speaker label.
                line = value.Line.Text;

                if (palette != null)
                {
                    text.text = LineView.PaletteMarkedUpText(line, palette);
                }
                else
                {
                    text.text = line.Text;
                }

                string authoredText = text.text;
                var choice=FormatChoice(authoredText,value.Line.Metadata,value.IsAvailable);
                text.text=choice.caption;
                selectedOrder=choice.order;
                var tooltip=GetComponent<CampaignChoiceTooltip>();
                if(tooltip==null)tooltip=gameObject.AddComponent<CampaignChoiceTooltip>();
                tooltip.Hint=choice.detail;
                text.font = ImperialTheme.Font;
                text.fontSharedMaterial = ChoiceInk(text.font);
                text.UpdateMeshPadding();
                text.fontSize = 24;text.fontStyle=FontStyles.Normal;
                text.enableAutoSizing = true;
                text.fontSizeMin = 20; text.fontSizeMax = 26;
                text.enableWordWrapping = true;
                text.alignment = TextAlignmentOptions.MidlineLeft;
                text.margin = new Vector4(18,8,18,8);
                var tr = text.rectTransform;
                tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
                tr.offsetMin = tr.offsetMax = Vector2.zero;
                var background = GetComponent<UnityEngine.UI.Image>();
                ImperialTheme.Button(this); var glow=colors;glow.highlightedColor=new Color(1.3f,1.22f,1.06f);glow.colorMultiplier=1.15f;glow.fadeDuration=.10f;colors=glow;
                if(!value.IsAvailable)text.color=new Color(.67f,.66f,.62f);
                var border=GetComponent<UnityEngine.UI.Outline>();if(border==null)border=gameObject.AddComponent<UnityEngine.UI.Outline>();border.enabled=false;
                var badge = GetComponentInChildren<FocusIcon>(true);
                if(badge != null) badge.gameObject.SetActive(false);
                int focus = -1;
                if(value.Line.Metadata != null)
                    foreach(var tag in value.Line.Metadata)
                        if(tag.StartsWith("focus:")) int.TryParse(tag.Substring(6), out focus);
                if(focus >= 0 && focus < 5)
                {
                    if(badge == null)
                    {
                        var obj = new GameObject("Focus emblem",typeof(RectTransform),typeof(FocusIcon));
                        obj.transform.SetParent(transform,false); badge=obj.GetComponent<FocusIcon>();
                        var rect=obj.GetComponent<RectTransform>();
                        rect.anchorMin=rect.anchorMax=new Vector2(0,.5f); rect.pivot=new Vector2(0,.5f);
                        rect.anchoredPosition=new Vector2(12,0); rect.sizeDelta=new Vector2(68,68);
                        badge.raycastTarget=false;
                    }
                    badge.Focus=focus; badge.SetVerticesDirty(); badge.gameObject.SetActive(true);
                    text.margin=new Vector4(94,8,22,8);
                    // Always retain a written label alongside the emblem.
                    bool openingFocus = System.Array.IndexOf(value.Line.Metadata, "opening-focus") >= 0;
                    text.text="<b>"+FocusIcon.Names[focus]+"</b> — "+(openingFocus ? authoredText : text.text);
                    if (openingFocus) selectedOrder = FocusIcon.Names[focus];
                }
                text.text=text.text.Replace("<b>","").Replace("</b>","");
                var mark=transform.Find("Historical note");
                if(mark!=null)mark.gameObject.SetActive(false);
                string note=value.Line.Metadata?.Contains("history:refusal")==true?"Constantine XI refused to surrender. Doukas reports his reply in the final negotiations of May 1453. This line adapts that account for the opening audience. The exact words and day are uncertain.":
                    value.Line.Metadata?.Contains("history:chain")==true?"On 2 April 1453 Constantine ordered Bartolomeo Soligo to stretch the chain to Pera. Nicolò Barbaro, Diary of the Siege, entry for 2 April.":
                    value.Line.Metadata?.Contains("history:command")==true?"Giustiniani arrived on 29 January 1453. He commanded the defence near the Gate of St Romanos. See The Fall of Constantinople to the Ottomans, introduction. The game broadens his command.":null;
                if(note!=null){
                    if(mark==null){
                        var h=CampaignHUD.Label(transform,"H",new Vector2(1,1),new Vector2(1,1),18);
                        h.name="Historical note";mark=h.transform;
                        h.rectTransform.pivot=Vector2.one;h.rectTransform.anchoredPosition=new Vector2(-8,-7);h.rectTransform.sizeDelta=new Vector2(30,27);
                        h.alignment=TextAlignmentOptions.Center;h.color=new Color(1,.82f,.42f);h.raycastTarget=true;
                        mark.gameObject.AddComponent<CampaignChoiceTooltip>();
                    }
                    mark.GetComponent<CampaignChoiceTooltip>().Hint=note;mark.gameObject.SetActive(true);
                    var margin=text.margin;margin.z=42;text.margin=margin;
                }
                interactable = value.IsAvailable;
            }
        }

        public float PreferredHeight(float width)
        {
            text.enableAutoSizing=false;text.fontSize=24;
            return Mathf.Max(94,text.GetPreferredValues(text.text,Mathf.Max(100,width-160),9999).y+40);
        }

        // If we receive a submit or click event, invoke our "we just selected
        // this option" handler.
        public void OnSubmit(BaseEventData eventData)
        {
            InvokeOptionSelected();
        }

        bool reviewing;
        void ReviewOffer(){
            reviewing=true;
            var canvas=GetComponentInParent<Canvas>().rootCanvas;
            var layer=CampaignHUD.Panel(canvas.transform,"Envoy terms",Vector2.zero,new Vector2(1,.88f));
            layer.GetComponent<UnityEngine.UI.Image>().color=new Color(.01f,.04f,.07f,1);
            layer.transform.SetAsLastSibling();
            var blocker=layer.AddComponent<CanvasGroup>();
            blocker.blocksRaycasts=true;
            var group=transform.parent.gameObject.AddComponent<CanvasGroup>();
            group.interactable=false;
            ImperialTheme.Panel(layer);
            SurrenderTerms.Charter(layer.transform,true);
            void Close(){
                group.interactable=true;Destroy(group);reviewing=false;layer.SetActive(false);Destroy(layer);
            }
            var back=CampaignHUD.MakeButton(layer.transform,"Return to the envoy",new Vector2(.09f,.025f),new Vector2(.46f,.113f),()=>{Close();UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(gameObject);});
            CampaignHUD.MakeButton(layer.transform,"Confirm surrender",new Vector2(.54f,.025f),new Vector2(.91f,.113f),()=>{
                if(!reviewing)return;
                Close();
                SurrenderTerms.Request();
                if(SurrenderTerms.Accept(out _)){
                    DecisionJournal.Record("envoy-terms","The keys of Constantinople","You accepted the Sultan’s terms.",true);
                    FindObjectOfType<EventUI>()?.gameObject.SetActive(false);
                    CampaignHUD.Instance.CheckEnding();
                }
            });
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(back.gameObject);
        }
        public void InvokeOptionSelected()
        {
            // turns out that Selectable subclasses aren't intrinsically interactive/non-interactive
            // based on their canvasgroup, you still need to check at the moment of interaction
            if (!IsInteractable())
            {
                return;
            }

            // We only want to invoke this once, because it's an error to
            // submit an option when the Dialogue Runner isn't expecting it. To
            // prevent this, we'll only invoke this if the flag hasn't been cleared already.
            if (hasSubmittedOptionSelection == false)
            {
                  if(reviewing)return;
                  if(Option.Line.Metadata?.Contains("envoy-terms")==true){ReviewOffer();return;}
                ButtonAudio.Play();
                FindObjectOfType<EventUI>()?.RecordChoice(Option.Line.Text.Text,selectedOrder);
                OnOptionSelected.Invoke(Option);
                hasSubmittedOptionSelection = true;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if(eventData.button!=PointerEventData.InputButton.Left) return;
            InvokeOptionSelected();
        }

        // If we mouse-over, we're telling the UI system that this element is
        // the currently 'selected' (i.e. focused) element. 
        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.Select();
        }

        static readonly Regex FocusNote=new Regex(@"<color=[^>]+><i>\[Focus - [^\]]+\]</i></color>\s*",RegexOptions.IgnoreCase);
        static readonly Regex CostNote=new Regex(@"(?:<color=[^>]+><i>)?\[Cost\s*[-:]\s*(?<cost>[^\]]+)\](?:</i></color>)?|\((?<cost>[\d, ]+ gold)\)",RegexOptions.IgnoreCase);
        static readonly Regex SpendSentence=new Regex(@"(?<=[.!?]\s)Spend (?<cost>[\d, ]+ (?:gold|provisions|ammunition|materials|secrets?))(?=[.;]|$)[.;]?\s*",RegexOptions.IgnoreCase);
        static readonly Regex LegacyEffects=new Regex(
            @"(?:<color=[^>]+><i>)?\[(?<note>[^\]]+)\](?:</i></color>)?",RegexOptions.IgnoreCase);
        static readonly Regex StatDelta=new Regex(
            @"\b(?<stat>army morale|troop morale|public morale|clergy support|noble support|Galata goodwill|[\p{L}’'-]+ loyalty|health|infantry lethality|enemy casualties in assaults|cannon lethality|wall repair gold costs|ranged lethality)\s*[:=]?\s*(?<sign>[+−-])\s*\d+(?:\.\d+)?(?:%|\s+points?)?",
            RegexOptions.IgnoreCase);
        static readonly Regex SentenceEnd=new Regex(@"[.!?](?=\s|$)");
        static readonly Dictionary<string,string> RequirementNames=new Dictionary<string,string>{
            {"iMoney","gold"},{"iProvisions","provisions"},{"iMaterials","materials"},{"iAmmunition","ammunition"},
            {"iSecrets","Secrets"},{"iVarangians","Varangians"},{"iInfantry","infantry"},{"iArchers","archers"},
            {"iCavalry","cavalry"},{"iSpies","agents"},{"iEngines","engines"},{"iEngineers","engineers"},
            {"iShips","warships"},{"iHealers","monks"},{"iEnvoys","envoys"}
        };

        internal static (string caption,string order,string detail) FormatChoice(string source,IEnumerable<string> tags,bool available)
        {
            tags=tags??Array.Empty<string>();
            string Tag(string name)=>tags.FirstOrDefault(t=>t.StartsWith(name+":",StringComparison.Ordinal))?.Substring(name.Length+1).Replace("__"," · ").Replace('_',' ');
            string body=FocusNote.Replace(source,"").Trim();
            // Yarn expands these figures in the localized line before we lay out the card.
            int previewStart=body.IndexOf(" | ",StringComparison.Ordinal);
            string livePreview=null;
            if(previewStart>=0)
            {
                livePreview=body.Substring(previewStart+3);
                body=body.Substring(0,previewStart);
            }
            string cost=Tag("cost");
            body=CostNote.Replace(body,m=>{if(cost==null)cost=m.Groups["cost"].Value.Trim();return "";});
            body=SpendSentence.Replace(body,m=>{if(cost==null)cost=m.Groups["cost"].Value.Trim();return "";}).Trim();
            var notes=new List<string>();
            body=LegacyEffects.Replace(body,m=>{
                string note=m.Groups["note"].Value;
                if(!Regex.IsMatch(note,@"\d|^(?:Risk|High casualties|Lose morale|Gain morale)\b",RegexOptions.IgnoreCase))return m.Value;
                if(available && cost==null && Regex.IsMatch(note,@"^(?:Risk|High casualties|Lose morale)\b",RegexOptions.IgnoreCase))cost=note;
                else if(Tag("inspect")==null && !Regex.IsMatch(note,@"\d+%") && available)
                {
                    if(cost!=null)note=Regex.Replace(note,@"^Gold\s*[-−]\s*[\d, ]+\s*;\s*","",RegexOptions.IgnoreCase);
                    notes.Add(DescribeDirection(note));
                }
                return "";
            }).Trim();
            // Remove standalone payment clauses that repeat the structured price.
            if(cost!=null && Regex.IsMatch(cost,@"^[\d, ]+ [\p{L} ]+$")){
                string price=Regex.Escape(cost);
                price=Regex.Replace(price,@"[\d,]+",m=>string.Join(",?",m.Value.Replace(",","").ToCharArray()));
                body=Regex.Replace(body,@"(?<=[.!?])\s+(?:(?:lose|pay|spend)\s+)?"+price+@"\s*[;.]\s*"," ",RegexOptions.IgnoreCase).Trim();
            }
            string order=Tag("order");
            string context=body;
            if(order==null)
            {
                var end=SentenceEnd.Match(body);
                int split=end.Success?end.Index+1:body.Length;
                order=body.Substring(0,split);
                context=body.Substring(split).TrimStart();
            }
            context=DescribeDirection(context);
            string probability=Tag("odds");
            int odds=probability=="rumeli"?PreparationCampaign.RumeliChance():
                probability=="naval"?NavalState.VictoryChance:
                probability=="vanguard"?Math.Min(100,DailyLifeEvents.I("iCavalry")/10+10):
                probability=="charge"?Math.Min(100,DailyLifeEvents.I("iCavalry")/10+20):
                int.TryParse(probability,out int fixedOdds)?fixedOdds:-1;
            string chance=odds>=0?ChanceWord(odds):null;
            string detail=Tag("inspect");
            bool known=Tag("intel")=="public"||(EspionageSystem.HasDetailedIntelligence&&(Tag("intel")=="camp"||Tag("intel")=="galata"&&PreparationCampaign.GalataState==0));
            if(!available || !known)detail=null;
            else if(chance!=null)detail=odds+"% chance of success"+(detail==null?"":"\n"+detail);

            var commitments=new List<string>();
            if(available)
            {
                if(!string.IsNullOrEmpty(livePreview))commitments.Add(livePreview);
                if(cost!=null)cost=string.Join(" · ",cost.Split(new[]{" · "},StringSplitOptions.RemoveEmptyEntries).Where(term=>!MentionsTerm(body,term)));
                if(!string.IsNullOrEmpty(cost))commitments.Add("<b>Cost</b> · "+Regex.Replace(cost,@"(?<![\d,])\d{4,}(?![\d,])",m=>long.TryParse(m.Value,out long amount)?amount.ToString("N0"):m.Value));
                string reward=Tag("reward");
                if(reward!=null && !MentionsTerm(body,reward))commitments.Add("<b>Gain</b> · "+reward);
                if(chance!=null)commitments.Add("<b>Chance</b> · "+chance);
                if(notes.Count>0 && detail==null && (cost==null || chance==null))
                    commitments.Add(string.Join(" · ",notes));
            }
            else commitments.Add(UnavailableReason(tags));
            if(Tag("terms") is string terms)commitments.Insert(0,terms);
            string caption=order+(context.Length==0?"":"  "+context);
            if(commitments.Count>0)caption+="\n<color="+(available?"#B8CFDA":"#9A9D98")+">"+string.Join("  ·  ",commitments)+"</color>";
            return (caption,EventDecisionHistory.Plain(order),detail);
        }

        static bool MentionsTerm(string body,string term)
        {
            string Normalize(string s)=>Regex.Replace(s.Replace(",",""),@"\s+"," ").Trim();
            return Regex.IsMatch(Normalize(body),@"(?<![\w])"+Regex.Escape(Normalize(term))+@"(?![\w])",RegexOptions.IgnoreCase);
        }

        static string DescribeDirection(string text)=>StatDelta.Replace(text,m=>{
            string stat=m.Groups["stat"].Value.ToLowerInvariant();
            if(stat=="troop morale")stat="army morale";
            return (m.Groups["sign"].Value=="+"?"Increase ":"Reduce ")+stat;
        });

        internal static string ChanceWord(int chance)
        {
            if(chance>=100)return "Certain";
            if(chance>=90)return "Expected";
            if(chance>55)return "Likely";
            if(chance>=45)return "Even";
            if(chance>=25)return "Unlikely";
            if(chance>=10)return "Slim";
            return "Remote";
        }

        static string UnavailableReason(IEnumerable<string> tags)
        {
            foreach(string tag in tags)
            {
                if(tag.StartsWith("alreadyknown:",StringComparison.Ordinal) && VariableSingleton.GetBoolVariable(tag.Substring(13)))return "Technology already known";
                if(tag.StartsWith("locked:",StringComparison.Ordinal))return tag.Substring(7).Replace('_',' ');
                if(tag.StartsWith("needfocus:",StringComparison.Ordinal)&&int.TryParse(tag.Substring(10),out int focus)&&focus>=0&&focus<FocusIcon.Names.Length&&DailyLifeEvents.I("iFocus")!=focus)
                    return "Requires "+FocusIcon.Names[focus];
                if(tag.StartsWith("needflag:",StringComparison.Ordinal))
                {
                    string key=tag.Substring(9);
                    if(VariableSingleton.GetBoolVariable(key))continue;
                    int courtier=Array.IndexOf(CourtRoster.Keys,key);
                    if(courtier>=0)return "Requires "+CourtRoster.Names[courtier]+" in service";
                    if(key=="bStraitsOpen")return "Requires open straits";
                    if(key=="bTruce")return "Requires a truce";
                    if(key=="bSecretRomanTunnel")return "Requires the hidden tunnels";
                }
                if(!tag.StartsWith("need:",StringComparison.Ordinal))continue;
                string[] parts=tag.Split(':');
                if(parts.Length!=3||!int.TryParse(parts[2],out int amount)||!RequirementNames.TryGetValue(parts[1],out string label))continue;
                int have=DailyLifeEvents.I(parts[1]);
                if(have<amount)return "Requires "+amount.ToString("N0")+" "+label+" · "+have.ToString("N0")+" available";
            }
            return "Unavailable";
        }
    }
}
