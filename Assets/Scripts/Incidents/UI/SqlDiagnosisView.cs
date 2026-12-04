using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CyberDefense.UI;
// Pattern selection is translated to the existing evidence mask; Fusion judges the answer.
public class SqlDiagnosisView : MonoBehaviour
{
    private MinigameGuide contextGuide;
    const int Required=3;            // evidencias necesarias (filas 0, 2 y 4)
    const int NormalRows=0b101010;   // filas 1, 3 y 5: tráfico normal, nunca son evidencia
    public static int MarkedCount { get; private set; }
    public static bool IsValidSelection { get; private set; }
    CooperativeIncident mission;Action report;Button confirm;TMP_Text clue,feedback,timer,counter;Button[] cells=new Button[48];Image timeFill;int rowMask,incident=-1;int sentRevision=-1;float sentAt;
    // Orden de filas y su relación con la máscara NO cambia: 0 comando, 2 sin clave, 4 cuentas = evidencias.
    readonly string[] rows={"XCOMANDO","HORARIOX","SINCLAVE","MISNOTAS","XCUENTAS","PUBLICOX"};
    readonly int[] wordStart={1,0,0,0,1,0};   // las letras fuera de la palabra son relleno
    readonly int[] wordLength={7,7,8,8,7,7};
    readonly string[] names={"COMANDO","HORARIO","SIN CLAVE","MIS NOTAS","CUENTAS","PÚBLICO"};
    readonly string[] meanings={
        "COMANDO: el texto escrito en el formulario se ejecutó como una orden. Es evidencia de ataque.",
        "HORARIO: es información pública. Verla no demuestra un ataque. Es tráfico normal.",
        "SIN CLAVE: la búsqueda se saltó la comprobación de acceso. Es evidencia de ataque.",
        "MIS NOTAS: una sesión válida lee sus propios datos. Es tráfico normal.",
        "CUENTAS: sin iniciar sesión, el servidor devolvió cuentas privadas. Es evidencia de ataque.",
        "PÚBLICO: consultar información pública está permitido. Es tráfico normal."};
    public static int EvidenceForRequest(int index)=>index==1?7:index==0?1:8;
    int Mask(){int value=0;for(int r=0;r<6;r++)if((rowMask&(1<<r))!=0)value|=r==0?1:r==2?2:r==4?4:8;return value;}
    int Count(){int n=0;for(int r=0;r<6;r++)if((rowMask&(1<<r))!=0)n++;return n;}
    string WrongNames(){string s="";for(int r=0;r<6;r++)if((NormalRows&rowMask&(1<<r))!=0)s+=(s.Length>0?", ":"")+names[r];return s;}
    void UpdateCounter(){if(counter==null)return;int n=Count();counter.text="EVIDENCIAS MARCADAS: "+n+"/"+Required;counter.color=n==Required?FieldUI.Green:n>Required?FieldUI.Red:FieldUI.Cyan;}
    public void Build(Action openReport)
    {
        report=openReport;var sharedArt=MinigameArtCatalog.Load();FieldUI.Panel(transform,"Pattern background",0,0,1,1,CyberPalette.DarkBg);MinigameUiFx.AddScanlineOverlay(transform,sharedArt,0.05f);
        if(sharedArt!=null&&sharedArt.iconDatabase!=null)MinigameUiFx.IconSprite(transform,"SqlIcon",sharedArt.iconDatabase,.035f,.905f,.078f,.98f,CyberPalette.Cyan);
        FieldUI.Text(transform,"Title","PATTERN SCAN / SQL INJECTION",30,sharedArt!=null&&sharedArt.iconDatabase!=null?.088f:.035f,.90f,.72f,.99f,FieldUI.Cyan,true).alignment=TextAlignmentOptions.Center;
        timer=FieldUI.Text(transform,"Clock","",20,.73f,.90f,.89f,.99f,FieldUI.Muted,true);timer.alignment=TextAlignmentOptions.Center;
        FieldUI.Text(transform,"Instruction","Selecciona las "+Required+" evidencias del ataque.",22,.035f,.80f,.97f,.90f);
        var matrix=FieldUI.Panel(transform,"Character matrix",.035f,.20f,.59f,.78f,FieldUI.Hex("080F14"));
        if(sharedArt!=null&&sharedArt.panelTechA!=null)MinigameUiFx.ApplySprite(matrix,sharedArt.panelTechA,new Color(.75f,.95f,.95f,.9f),true);
        for(int r=0;r<6;r++)for(int c=0;c<8;c++){int row=r,index=r*8+c;float x=c/8f,y=1-(r+1)/6f;cells[index]=FieldUI.Button(matrix.transform,"Pattern cell "+index,rows[r][c].ToString(),x+.004f,y+.008f,x+.121f,y+.158f,()=>{rowMask^=1<<row;clue.text="FILA "+(row+1)+" · "+meanings[row]+((rowMask&(1<<row))!=0?"\n[MARCADA]":"\n[SIN MARCAR]");UpdateCounter();});var t=cells[index].GetComponentInChildren<TMP_Text>();FieldUI.FitText(t,26,20);t.margin=new Vector4(3f,2f,3f,2f);}
        var info=FieldUI.Panel(transform,"Evidence clue",.62f,.20f,.97f,.78f);
        if(sharedArt!=null&&sharedArt.cardCyan!=null)MinigameUiFx.ApplySprite(info,sharedArt.cardCyan,new Color(.75f,.95f,1f,.9f),true);
        if(sharedArt!=null&&sharedArt.iconDocument!=null)MinigameUiFx.IconSprite(info.transform,"DocIcon",sharedArt.iconDocument,.05f,.76f,.20f,.94f,CyberPalette.Cyan);else FieldUI.Icon(info.transform,"scan",.05f,.75f,.21f,.95f);FieldUI.Text(info.transform,"Heading","PISTA DE LA FILA",23,.25f,.76f,.95f,.95f,FieldUI.Cyan,true).alignment=TextAlignmentOptions.Center;
        clue=FieldUI.Text(info.transform,"Clue","Toca una fila para leer su pista. Marca solo las filas que demuestran un ataque.",21,.07f,.34f,.93f,.73f);clue.alignment=TextAlignmentOptions.TopLeft;
        counter=FieldUI.Text(info.transform,"Evidence counter","",22,.06f,.21f,.94f,.33f,FieldUI.Cyan,true);counter.alignment=TextAlignmentOptions.Center;
        FieldUI.Text(info.transform,"Target","Servidor afectado: SRV-01",21,.06f,.05f,.94f,.19f,FieldUI.Cyan);
        feedback=FieldUI.Text(transform,"Feedback","",22,.035f,.025f,.63f,.17f,FieldUI.Muted);
        confirm=FieldUI.Button(transform,"Confirmar solicitud","CONFIRMAR EVIDENCIAS",.65f,.04f,.97f,.15f,()=>{if(mission.CurrentStep==2){report();return;}if(Count()!=Required)return;sentRevision=mission.Revision;sentAt=Time.unscaledTime;mission.Submit(-1,Mask());},true);
        var bar=FieldUI.Panel(transform,"Retry track",.035f,.18f,.97f,.19f,FieldUI.PanelColor);timeFill=FieldUI.Panel(bar.transform,"Time",0,0,1,1,FieldUI.Cyan).GetComponent<Image>();
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("SQL_MATRIX",matrix.GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("SQL_CLUE_PANEL",info.GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("SQL_CONFIRM_BTN",confirm.GetComponent<RectTransform>());
        MarkedCount=0;
        IsValidSelection=false;
        UpdateCounter();
        contextGuide = FieldUI.AddHelp(transform);
        contextGuide.Configure(new Vector4(.035f,.80f,.89f,.895f), new[] { (RectTransform)matrix.transform, (RectTransform)confirm.transform }, new[] { "Selecciona filas y confirma", "Abre el reporte" }, transform.Find("Instruction").GetComponent<TMP_Text>());
    }
    public void Refresh(CooperativeIncident m,RoleType role)
    {
        mission=m;if(incident!=m.IncidentNumber){incident=m.IncidentNumber;rowMask=0;sentRevision=-1;}
        bool done=m.CurrentStep==2,owner=role==RoleType.Pentester;bool pending=sentRevision==m.Revision&&Time.unscaledTime-sentAt<2;float retry=m.RetryAfter.RemainingTime(m.Runner)??0;bool near=m.IsNear(m.Runner.LocalPlayer,RoleType.Pentester,out _);
        int count=Count();MarkedCount=count;IsValidSelection=(count==Required && Mask()==7);bool failed=m.Feedback==IncidentFeedback.StepFailed&&m.LastFeedbackStep==1;
        for(int i=0;i<48;i++)
        {
            int row=i/8,col=i%8;bool picked=(rowMask&(1<<row))!=0,wrong=failed&&picked&&(NormalRows&(1<<row))!=0,filler=col<wordStart[row]||col>=wordStart[row]+wordLength[row];
            var b=cells[i];b.interactable=owner&&!done&&!pending&&retry<=0;var colors=b.colors;colors.normalColor=wrong?FieldUI.Hex("5E3131"):picked?FieldUI.Hex("315E36"):FieldUI.Hex("101E24");b.colors=colors;
            b.GetComponentInChildren<TMP_Text>().color=wrong?FieldUI.Red:picked?(filler?FieldUI.Hex("4F7F55"):FieldUI.Green):filler?FieldUI.Hex("2C3E45"):FieldUI.Muted;
        }
        UpdateCounter();
        confirm.interactable=owner&&!pending&&(done||(count==Required&&near&&!m.Operating&&retry<=0));confirm.GetComponentInChildren<TMP_Text>().text=done?"PREPARAR REPORTE":"CONFIRMAR EVIDENCIAS ("+count+"/"+Required+")";
        timer.text=retry>0?"REINTENTO "+Mathf.CeilToInt(retry)+" s":TimeSpan.FromSeconds(m.Elapsed).ToString(@"mm\:ss")+" / MISIÓN";
        timeFill.rectTransform.anchorMax=new Vector2(retry>0?Mathf.Clamp01(retry/Mathf.Max(1,m.Definition.wrongReportDelay)):done?1:Mathf.Clamp01(count/(float)Required),1);
        feedback.color=done?FieldUI.Green:m.Feedback==IncidentFeedback.StepFailed?FieldUI.Red:FieldUI.Muted;
        string wrongNames=WrongNames();
        feedback.text=done?"Correcto: el formulario se usó como una orden y se saltó el acceso. Esto es SQL Injection.":!owner?"El Pentester está analizando los registros.":!near?"Acércate al servidor para confirmar.":(retry>0||failed)?(wrongNames.Length>0?"Error: "+wrongNames+" es tráfico normal y no prueba un ataque. Quita esa fila y busca una pista de ataque.":"Falta una evidencia. Busca filas donde una orden se ejecutó, se saltó el acceso o se vieron cuentas privadas."):count==0?"Toca una fila para leer su pista y marcarla.":count<Required?"Faltan "+(Required-count)+" evidencia(s). Toca otra fila para leer su pista.":count>Required?"Marcaste de más: quita "+(count-Required)+" fila(s) para poder confirmar.":"Listo: pulsa CONFIRMAR EVIDENCIAS. Toca una fila otra vez para quitarla.";
        if(!string.IsNullOrEmpty(m.LocalError))feedback.text=m.LocalError;
        contextGuide.Observe(m.CurrentStep > 2 ? 2 : m.CurrentStep == 2 ? 1 : 0, role == RoleType.Pentester);
    }
}
