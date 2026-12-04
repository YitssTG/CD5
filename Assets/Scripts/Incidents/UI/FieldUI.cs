using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public static class FieldUI
{
    public static Color Bg=Hex("0B1420"),PanelColor=Hex("142435"),Cyan=Hex("48D9E8"),Green=Hex("A4EE75"),Red=Hex("FF8185"),White=Hex("E4EDF5"),Muted=Hex("8FA9B9");
    public static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
    public static GameObject Panel(Transform p,string name,float x,float y,float x2,float y2,Color? color=null)
    {var go=UIFactory.CreatePanel(name,p,new Vector2(x,y),new Vector2(x2,y2),color??PanelColor,0,null);go.GetComponent<Image>().sprite=Resources.Load<Sprite>("ReferenceUI/fill");return go;}
    public static TMP_Text Text(Transform p,string name,string value,float size,float x,float y,float x2,float y2,Color? color=null,bool mono=false)
    {var t=CyberIncidentUI.Text(p,name,value,size,new Vector2(x,y),new Vector2(x2,y2),color??White);var f=Resources.Load<TMP_FontAsset>("FieldTerminalMono");if(f!=null)t.font=f;t.margin=new Vector4(4f,2f,4f,2f);t.alignment=value.Contains("\n")?TextAlignmentOptions.TopLeft:TextAlignmentOptions.MidlineLeft;FitText(t,size);return t;}
    public static void FitText(TMP_Text text, float maximum, float? minimum = null)
    {
        text.enableAutoSizing = true;
        text.fontSizeMin = minimum ?? Mathf.Ceil(maximum * .8f);
        text.fontSizeMax = maximum;
    }

    public static Image Icon(Transform p,string icon,float x,float y,float x2,float y2,Color? color=null)
    {var image=CyberIncidentUI.Icon(p,icon,new Vector2(x,y),new Vector2(x2,y2),color??Cyan);image.sprite=Resources.Load<Sprite>("FieldUI/"+icon)??CyberIncidentUI.Sprite(icon);return image;}
    public static Button Button(Transform p,string name,string label,float x,float y,float x2,float y2,Action action,bool primary=false)
    {var b=CyberIncidentUI.Button(p,name,label,new Vector2(x,y),new Vector2(x2,y2),action);Style(b,primary);return b;}
    public static void Style(Button b,bool primary=false)
    {var art=CyberDefense.UI.MinigameArtCatalog.Load();b.image.sprite=(art!=null?(primary?art.cardGreen:art.cardSlate):null)??Resources.Load<Sprite>("FieldUI/button")??Resources.Load<Sprite>("ReferenceUI/fill");b.image.type=b.image.sprite!=null&&b.image.sprite.border!=Vector4.zero?Image.Type.Sliced:Image.Type.Simple;var c=b.colors;bool hasArt=art!=null&&b.image.sprite!=null&&b.image.sprite.name.StartsWith("su_card");c.normalColor=hasArt?Color.white:primary?Green:PanelColor;c.highlightedColor=hasArt?new Color(.78f,1f,.93f,1f):primary?Color.white:Hex("235565");c.selectedColor=c.highlightedColor;c.pressedColor=Cyan;c.disabledColor=hasArt?new Color(.48f,.54f,.56f,.7f):new Color(.18f,.24f,.29f,.7f);c.colorMultiplier=1;b.colors=c;b.image.color=Color.white;var t=b.GetComponentInChildren<TMP_Text>();t.color=White;FitText(t,22,17);var f=Resources.Load<TMP_FontAsset>("FieldTerminalMono");if(f!=null)t.font=f;t.margin=new Vector4(8f,4f,8f,4f);t.alignment=TextAlignmentOptions.Center;if(b.GetComponent<CyberDefense.UI.CyberButtonFeedback>()==null)b.gameObject.AddComponent<CyberDefense.UI.CyberButtonFeedback>();}
    public static string State(CooperativeIncident m)=>m.Phase==MissionPhase.Complete?"RESUELTO":m.Phase==MissionPhase.Interrupted?"INTERRUMPIDO":m.IsPhishing?(m.CurrentStep>=3?"EN VERIFICACIÓN":m.CurrentStep>=2?"EN CONTENCIÓN":m.CurrentStep==1?"EN ANÁLISIS":"PENDIENTE"):(m.CurrentStep>=6?"EN VERIFICACIÓN":m.CurrentStep>=4?"EN CONTENCIÓN":m.TicketState==TicketStatus.Submitted?"ENVIADO":m.CurrentStep>0?"EN ANÁLISIS":"PENDIENTE");
}
