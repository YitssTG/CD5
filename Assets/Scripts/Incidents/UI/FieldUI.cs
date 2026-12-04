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

    public static MinigameGuide AddHelp(Transform parent)
    {
        var guide = parent.gameObject.AddComponent<MinigameGuide>();
        guide.Build();
        MinimalTechUI.Apply(parent, true);
        return guide;
    }

    public static Image Icon(Transform p,string icon,float x,float y,float x2,float y2,Color? color=null)
    {var image=CyberIncidentUI.Icon(p,icon,new Vector2(x,y),new Vector2(x2,y2),color??Cyan);image.sprite=Resources.Load<Sprite>("FieldUI/"+icon)??CyberIncidentUI.Sprite(icon);return image;}
    public static Button Button(Transform p,string name,string label,float x,float y,float x2,float y2,Action action,bool primary=false)
    {var b=CyberIncidentUI.Button(p,name,label,new Vector2(x,y),new Vector2(x2,y2),action);Style(b,primary);return b;}
    public static void Style(Button b,bool primary=false)
    {var art=CyberDefense.UI.MinigameArtCatalog.Load();b.image.sprite=(art!=null?(primary?art.cardGreen:art.cardSlate):null)??Resources.Load<Sprite>("FieldUI/button")??Resources.Load<Sprite>("ReferenceUI/fill");b.image.type=b.image.sprite!=null&&b.image.sprite.border!=Vector4.zero?Image.Type.Sliced:Image.Type.Simple;var c=b.colors;bool hasArt=art!=null&&b.image.sprite!=null&&b.image.sprite.name.StartsWith("su_card");c.normalColor=hasArt?Color.white:primary?Green:PanelColor;c.highlightedColor=hasArt?new Color(.78f,1f,.93f,1f):primary?Color.white:Hex("235565");c.selectedColor=c.highlightedColor;c.pressedColor=Cyan;c.disabledColor=hasArt?new Color(.48f,.54f,.56f,.7f):new Color(.18f,.24f,.29f,.7f);c.colorMultiplier=1;b.colors=c;b.image.color=Color.white;var t=b.GetComponentInChildren<TMP_Text>();t.color=White;FitText(t,22,17);var f=Resources.Load<TMP_FontAsset>("FieldTerminalMono");if(f!=null)t.font=f;t.margin=new Vector4(8f,4f,8f,4f);t.alignment=TextAlignmentOptions.Center;if(b.GetComponent<CyberDefense.UI.CyberButtonFeedback>()==null)b.gameObject.AddComponent<CyberDefense.UI.CyberButtonFeedback>();}
    public static string State(CooperativeIncident m)=>m.Phase==MissionPhase.Complete?"RESUELTO":m.Phase==MissionPhase.Interrupted?"INTERRUMPIDO":m.IsPhishing?(m.CurrentStep>=3?"EN VERIFICACIÓN":m.CurrentStep>=2?"EN CONTENCIÓN":m.CurrentStep==1?"EN ANÁLISIS":"PENDIENTE"):(m.CurrentStep>=6?"EN VERIFICACIÓN":m.CurrentStep>=4?"EN CONTENCIÓN":m.TicketState==TicketStatus.Submitted?"ENVIADO":m.CurrentStep>0?"EN ANÁLISIS":"PENDIENTE");
}


// Shared presentation for the tablet and the chrome surrounding the original game boards.
public static class MinimalTechUI
{
    public static readonly Color Background = FieldUI.Hex("0B151C");
    public static readonly Color Surface = FieldUI.Hex("13262F");
    public static readonly Color Border = FieldUI.Hex("29414B");
    public static readonly Color Accent = FieldUI.Hex("5EEAD4");
    public static readonly Color Success = FieldUI.Hex("4ADE80");
    public static readonly Color Warning = FieldUI.Hex("FBBF24");
    public static readonly Color Error = FieldUI.Hex("F87171");
    public static readonly Color Text = FieldUI.Hex("E2E8F0");
    public static readonly Color Secondary = FieldUI.Hex("94A3B8");
    public static TMP_FontAsset Font => MissionPresentationConfig.Load().interfaceFont ?? TMP_Settings.defaultFontAsset;

    public static void Bounds(RectTransform rect, float x, float y, float right, float top)
    {
        rect.anchorMin = new Vector2(x, y);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    public static void Solid(Image image, Color color, bool border = true)
    {
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.color = color;
        if (border)
        {
            var outline = image.GetComponent<Outline>() ?? image.gameObject.AddComponent<Outline>();
            outline.effectColor = Border;
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;
        }
    }

    public static void Button(Button button, bool primary = false)
    {
        Solid(button.image, Color.white);
        var colors = button.colors;
        colors.normalColor = primary ? Accent : Surface;
        colors.highlightedColor = primary ? FieldUI.Hex("99F6E4") : Border;
        colors.selectedColor = colors.normalColor;
        colors.pressedColor = FieldUI.Hex("3A796F");
        colors.disabledColor = primary ? Secondary : Surface;
        colors.colorMultiplier = 1f;
        button.colors = colors;
        var feedback = button.GetComponent<CyberDefense.UI.CyberButtonFeedback>();
        if (feedback != null) feedback.MinimalStyle = true;
        var label = button.GetComponentInChildren<TMP_Text>();
        label.font = Font;
        label.color = primary ? Background : Text;
        label.alignment = TextAlignmentOptions.Center;
        label.margin = new Vector4(12, 6, 12, 6);
        FieldUI.FitText(label, 23, 19);
    }

    public static void Apply(Transform root, bool minigame)
    {
        foreach (var image in root.GetComponentsInChildren<Image>(true))
        {
            var spriteName = image.sprite != null ? image.sprite.name : "";
            bool sharedPanel = spriteName.StartsWith("su_panel") || spriteName.StartsWith("su_card");
            if ((sharedPanel && image.GetComponent<Button>() == null) || image.transform == root)
                Solid(image, image.transform == root ? Background : Surface, image.transform != root);
            if (image.name.Contains("Scanline") || image.name == "HeaderLine")
                image.enabled = false;
        }
        foreach (var button in root.GetComponentsInChildren<Button>(true))
        {
            var spriteName = button.image.sprite != null ? button.image.sprite.name : "";
            // These boards animate Image.color directly, so their selectable tint stays neutral.
            if (minigame && (button.name.StartsWith("Casilla ") || button.name.StartsWith("Col ")))
            {
                Solid(button.image, button.image.color);
                var colors = button.colors;
                colors.normalColor = colors.selectedColor = colors.disabledColor = Color.white;
                button.colors = colors;
                continue;
            }
            // Specialized tile sprites remain on the original board buttons.
            if (!minigame || spriteName == "" || spriteName.StartsWith("su_") || button.name == "Memory action" || button.name == "Cerrar memoria")
                Button(button, spriteName.Contains("green") || button.name == "BruteAction" || button.name == "Memory action");
        }
        foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
        {
            bool technical = minigame && (text.name.StartsWith("Cell ") ||
                text.transform.parent.name.StartsWith("Col ") || text.name == "IP" ||
                text.transform.parent.name.StartsWith("Pattern cell "));
            if (!technical) text.font = Font;
            text.raycastTarget = false;
            if (text.GetComponentInParent<TMP_InputField>() != null) continue;
            text.margin = technical || text.name == "Badge" || text.name == "Phase number"
                ? Vector4.zero : new Vector4(8, 4, 8, 4);
            if (!minigame) text.color = Text;
            else if (text.color == FieldUI.Cyan || text.color == CyberDefense.UI.CyberPalette.Cyan) text.color = Accent;
            else if (text.color == FieldUI.Muted) text.color = Secondary;
            else if (text.color == FieldUI.White || text.color == Color.white) text.color = Text;
        }
    }
}
