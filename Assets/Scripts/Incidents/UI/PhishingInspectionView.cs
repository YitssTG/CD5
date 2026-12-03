using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class PhishingInspectionView : MonoBehaviour
{
    static readonly string[] Labels={"REMITENTE","ENLACE","ASUNTO","CUERPO","FIRMA"};
    static readonly string[] Values={"soporte@campus-seguro.invalid","acceso-campuss.invalid/verificar","¡Tu cuenta será suspendida en 10 minutos!","Escribe tu contraseña y código de acceso aquí.","Saludos, equipo de soporte."};
    static readonly string[] Accent={"#5CC8FF","#FFB45C","#F2E06B","#C7A0FF","#9FB3C2"};
    public static int MarkedCount { get; private set; }
    public static bool IsValidSelection { get; private set; }
    CooperativeIncident mission;Button[] clues=new Button[5];Button confirm;TMP_Text feedback,count;int mask,incident=-1;int sentRevision=-1;float sentAt;
    string note;float noteUntil;int shown=-1;
    static int Bits(int v){int n=0;for(int i=0;i<5;i++)if((v&(1<<i))!=0)n++;return n;}
    static string Line(int i,bool on){return(on?"<color=#A4EE75>[X] </color>":"<color=#8FA9B9>[  ] </color>")+"<color="+Accent[i]+"><b>"+Labels[i]+"</b></color>\n<color=#EAF2F7>"+Values[i]+"</color>";}
    void Toggle(int index)
    {
        mask^=1<<index;bool on=(mask&(1<<index))!=0;
        note=on?"Marcaste «"+Labels[index].ToLowerInvariant()+"». Asegúrate de poder explicar por qué es una señal.":"Quitaste «"+Labels[index].ToLowerInvariant()+"» de tus evidencias.";noteUntil=Time.unscaledTime+2.5f;
    }
    public void Build()
    {
        FieldUI.Panel(transform,"Mail inspector",0,0,1,1,FieldUI.Bg);FieldUI.Icon(transform,"mail",.03f,.88f,.09f,.99f);FieldUI.Text(transform,"Title","MAIL INSPECTOR / CORREO SIMULADO",29,.11f,.88f,.97f,.99f,FieldUI.Cyan,true);
        FieldUI.Text(transform,"Hint","Dominio oficial de entrenamiento: campus.invalid. Toca cada línea del correo y marca las 4 señales de engaño.",23,.035f,.77f,.97f,.88f);
        var mail=FieldUI.Panel(transform,"Message",.035f,.20f,.64f,.75f,FieldUI.Hex("182B3A"));
        for(int i=0;i<5;i++){int index=i;float y=.80f-i*.19f;clues[i]=FieldUI.Button(mail.transform,"Mail evidence "+i,Line(i,false),.025f,y,.975f,y+.17f,()=>Toggle(index));var t=clues[i].GetComponentInChildren<TMP_Text>();t.alignment=TextAlignmentOptions.MidlineLeft;t.richText=true;t.enableAutoSizing=true;t.fontSizeMin=14;t.fontSizeMax=24;}
        var info=FieldUI.Panel(transform,"Findings",.67f,.20f,.97f,.75f);FieldUI.Text(info.transform,"Heading","EVIDENCIAS",23,.07f,.80f,.95f,.96f,FieldUI.Cyan,true);count=FieldUI.Text(info.transform,"Count","",26,.07f,.59f,.95f,.79f,FieldUI.Green);count.richText=true;count.enableAutoSizing=true;count.fontSizeMin=14;count.fontSizeMax=26;
        FieldUI.Text(info.transform,"Guide","Compara remitente y enlace con el dominio oficial. La urgencia y pedir secretos son señales de riesgo. Un saludo, por sí solo, no lo es.",23,.07f,.04f,.94f,.57f,FieldUI.Muted);
        feedback=FieldUI.Text(transform,"Feedback","",23,.035f,.025f,.64f,.17f,FieldUI.Muted);feedback.enableAutoSizing=true;feedback.fontSizeMin=14;feedback.fontSizeMax=23;
        confirm=FieldUI.Button(transform,"Confirm phishing","CONFIRMAR DIAGNÓSTICO",.67f,.04f,.97f,.15f,()=>{sentRevision=mission.Revision;sentAt=Time.unscaledTime;if(mission.CurrentStep==1)mission.Submit(0);else mission.Submit(-1,mask);},true);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("PHISHING_MAIL_LINES",mail.GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("PHISHING_CONFIRM_BTN",confirm.GetComponent<RectTransform>());
        MarkedCount=0;
        IsValidSelection=false;
    }
    public void Refresh(CooperativeIncident m,RoleType role)
    {
        mission=m;if(incident!=m.IncidentNumber){incident=m.IncidentNumber;mask=0;sentRevision=-1;note=null;shown=-1;}
        bool done=m.CurrentStep>0,owner=role==RoleType.Pentester,pending=sentRevision==m.Revision&&Time.unscaledTime-sentAt<2;float retry=m.RetryAfter.RemainingTime(m.Runner)??0;bool near=m.IsNear(m.Runner.LocalPlayer,RoleType.Pentester,out _);
        for(int i=0;i<5;i++){bool on=(mask&(1<<i))!=0;clues[i].interactable=owner&&!done&&!pending&&retry<=0;var c=clues[i].colors;Color bg=on?FieldUI.Hex("315E36"):FieldUI.PanelColor;c.normalColor=bg;c.selectedColor=bg;clues[i].colors=c;if(shown!=mask)clues[i].GetComponentInChildren<TMP_Text>().text=Line(i,on);}
        shown=mask;int n=Bits(mask);MarkedCount=n;
        IsValidSelection=m.CurrentStep==0 && m.TryGetStep(out var activeStep) && activeStep.minigame != null && mask==MinigameSelection.CorrectMask(activeStep.minigame);
        string picked="";for(int i=0;i<5;i++)if((mask&(1<<i))!=0)picked+=(picked.Length>0?", ":"")+Labels[i].ToLowerInvariant();
        count.text=n+" / 4 marcadas"+(n>4?"\nSon demasiadas":n==4?"\nRevisa y confirma":"")+(n>0?"\n<size=60%><color=#8FA9B9>"+picked+"</color></size>":"");count.color=done?FieldUI.Green:n==0?FieldUI.Muted:n>4?FieldUI.Red:FieldUI.Cyan;
        confirm.interactable=owner&&near&&!pending&&retry<=0&&(done||mask!=0);confirm.GetComponentInChildren<TMP_Text>().text=done?"ENVIAR REPORTE":"CONFIRMAR DIAGNÓSTICO";
        bool noteOn=note!=null&&Time.unscaledTime<noteUntil&&!done&&owner;string msg;
        if(done)msg="Phishing confirmado. Envía el reporte para que el Administrador contenga el riesgo.";
        else if(!owner)msg="Tu compañero está inspeccionando el correo.";
        else if(retry>0)msg=(n>4?"Marcaste más de 4 señales. Quita las que, por sí solas, no prueben un engaño.":n<4?"Aún faltan señales. Relee cada línea y pregúntate qué quiere lograr el atacante.":"Hay 4 marcas, pero alguna no prueba el engaño: distingue lo verificable de lo meramente cortés.")+" Reintento en "+Mathf.CeilToInt(retry)+" s.";
        else if(noteOn)msg=note;
        else if(!near)msg="Acércate al servidor para confirmar el diagnóstico.";
        else msg="Toca una línea para marcarla o desmarcarla. No hay enlaces reales; puedes cerrar la tablet sin perder tu selección.";
        feedback.color=done?FieldUI.Green:retry>0?FieldUI.Red:noteOn?FieldUI.Cyan:FieldUI.Muted;feedback.text=msg;
        if(!string.IsNullOrEmpty(m.LocalError))feedback.text=m.LocalError;
    }
}
