using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class CyberIncidentUI
{
    public static readonly Color Navy=new Color(.025f,.055f,.09f);
    public static readonly Color Cyan=new Color(.15f,.9f,1);
    public static readonly Color Green=new Color(.3f,1,.65f);
    public static readonly Color Red=new Color(1,.34f,.4f);
    public static readonly Color Muted=new Color(.65f,.77f,.84f);
    public static Sprite Sprite(string name)=>Resources.Load<Sprite>("IncidentUI/"+name);
    public static GameObject Panel(string name,Transform parent,Vector2 min,Vector2 max,string sprite="frame")
    {
        var go=UIFactory.CreatePanel(name,parent,min,max,Color.white,0,null);
        var image=go.GetComponent<Image>(); image.sprite=Sprite(sprite); image.type=Image.Type.Sliced;
        return go;
    }
    public static TMP_Text Text(Transform parent,string name,string value,float size,Vector2 min,Vector2 max,Color? color=null)
    {
        var t=UIFactory.CreateText(name,parent,value,size,min,max,TextAlignmentOptions.TopLeft,color??Color.white,null);
        t.raycastTarget=false; t.richText=false; return t;
    }
    public static Image Icon(Transform parent,string name,Vector2 min,Vector2 max,Color? color=null)
    {
        var go=Panel(name,parent,min,max); var image=go.GetComponent<Image>();
        image.sprite=Sprite(name); image.type=Image.Type.Simple; image.preserveAspect=true;
        image.color=color??Cyan; image.raycastTarget=false; return image;
    }
    public static Button Button(Transform parent,string name,string label,Vector2 min,Vector2 max,Action click)
    {
        var b=UIFactory.CreateButton(name,parent,label,min,max,Color.white,null);
        b.image.sprite=Sprite("button"); b.image.type=Image.Type.Sliced;
        b.GetComponentInChildren<TMP_Text>().fontSize=24;
        b.onClick.AddListener(()=>click()); return b;
    }
}
