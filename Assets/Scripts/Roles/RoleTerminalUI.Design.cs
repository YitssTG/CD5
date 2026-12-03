using TMPro;
using UnityEngine;
using UnityEngine.UI;
public partial class RoleTerminalUI
{
    GameObject dashboard,ticketMeta;TMP_Text[] cardTitles=new TMP_Text[4],cardValues=new TMP_Text[4];Image[] cardIcons=new Image[4],operationSteps;TMP_Text deviceStatus,metadata,foot;float tabChangedAt;
    private void BuildDesign()
    {
        panel.AddComponent<RectMask2D>();panel.GetComponent<Image>().sprite=Resources.Load<Sprite>("ReferenceUI/fill");panel.GetComponent<Image>().color=FieldUI.Bg;
        FieldUI.Icon(panel.transform,"safe",.025f,.94f,.065f,.995f);
        title.rectTransform.anchorMin=new Vector2(.08f,.94f);title.rectTransform.anchorMax=new Vector2(.72f,.995f);title.fontSize=24;
        deviceStatus=FieldUI.Text(panel.transform,"Device state","",17,.73f,.945f,.92f,.99f,FieldUI.Red,true);
        string[] icons={"server","ticket","history","help"};for(int i=0;i<tabs.Length;i++){FieldUI.Icon(tabs[i].transform,icons[i],.035f,.15f,.16f,.85f);var label=tabs[i].GetComponentInChildren<TMP_Text>();label.rectTransform.anchorMin=new Vector2(.18f,0);label.rectTransform.anchorMax=Vector2.one;}
        dashboard=FieldUI.Panel(panel.transform,"Visual dashboard",.04f,.32f,.96f,.83f,FieldUI.Bg);dashboard.GetComponent<Image>().raycastTarget=false;
        string[] cardNames={"Situation","Objective","Team","Evidence"};for(int i=0;i<4;i++){
            float x=i%2*.51f,y=i<2?.52f:0;var card=FieldUI.Panel(dashboard.transform,cardNames[i],x,y,x+.49f,y+.48f);
            cardIcons[i]=FieldUI.Icon(card.transform,icons[i],.035f,.74f,.13f,.95f);
            cardTitles[i]=FieldUI.Text(card.transform,"Heading","",23,.17f,.73f,.96f,.95f,FieldUI.Cyan);
            cardValues[i]=FieldUI.Text(card.transform,"Value","",24,.04f,.05f,.96f,.70f,FieldUI.White);
        }
        ticketMeta=FieldUI.Panel(panel.transform,"Ticket metadata",.04f,.73f,.96f,.83f);metadata=FieldUI.Text(ticketMeta.transform,"Metadata","",20,.02f,.05f,.98f,.95f,FieldUI.White,true);
        operationSteps=new Image[7];for(int i=0;i<7;i++)operationSteps[i]=FieldUI.Panel(panel.transform,"Operation step "+i,.04f+i*.132f,.252f,.165f+i*.132f,.26f,FieldUI.PanelColor).GetComponent<Image>();
        foot=FieldUI.Text(panel.transform,"Device footer","CANAL COOPERATIVO    /    TAB guardar · F1 cursor · F2 chat · F3 equipo",14,.04f,.001f,.96f,.018f,FieldUI.Muted,true);
        foreach(var b in panel.GetComponentsInChildren<Button>(true))if(!b.transform.IsChildOf(sqlView.transform)&&!b.transform.IsChildOf(mailView.transform)&&!b.transform.IsChildOf(memoryView.transform)&&(bruteView==null||!b.transform.IsChildOf(bruteView.transform))&&(ipRoot==null||!b.transform.IsChildOf(ipRoot.transform)))FieldUI.Style(b,b==primary);
    }
    void ApplyDesign(CooperativeIncident m,bool sqlVisible,bool mailVisible,bool ipVisible)
    {
        bool done=m.Phase==MissionPhase.Complete;deviceStatus.text=FieldUI.State(m);deviceStatus.color=done?FieldUI.Green:FieldUI.Red;
        title.text="CYBERDEFENSE / "+(MyRole==RoleType.Admin?"ADMIN":"PENTESTER")+" / "+m.Definition.serverId;
        panel.GetComponent<Image>().color=FieldUI.Bg;
        for(int i=0;i<tabs.Length;i++){var c=tabs[i].colors;c.normalColor=i==page?FieldUI.Green:FieldUI.PanelColor;tabs[i].colors=c;tabs[i].GetComponentInChildren<TMP_Text>().color=i==page?FieldUI.Bg:FieldUI.White;foreach(var icon in tabs[i].GetComponentsInChildren<Image>())if(icon!=tabs[i].image)icon.color=i==page?FieldUI.Bg:FieldUI.Cyan;}
        for(int i=0;i<operationSteps.Length;i++){operationSteps[i].gameObject.SetActive(!ipVisible&&i<m.StepCount&&!sqlVisible&&!mailVisible);operationSteps[i].color=i<m.CurrentStep?FieldUI.Green:i==m.CurrentStep?FieldUI.Cyan:FieldUI.PanelColor;}
        bool visual=!ipVisible&&!sqlVisible&&!mailVisible&&!showForm&&!showReport&&(page==0||page==3||page==1);
        dashboard.SetActive(visual);ticketMeta.SetActive(!ipVisible&&page==1&&showReport&&!showDetails);
        if(showReport&&!ipVisible){var rr=(RectTransform)reportView.transform;rr.anchorMin=new Vector2(.04f,.34f);rr.anchorMax=new Vector2(.96f,page==1?.71f:.83f);}
        if(page==1&&showReport&&!ipVisible){var t=m.Ticket;metadata.text=TicketRules.Code(m.IncidentNumber,t.Version)+" / "+m.Definition.serverId+" / "+FieldUI.State(m)+"\nPrioridad: "+TicketRules.SeverityName(t.Severity)+" · Responsables: Pentester / Administrador";}
        if(!visual)return;bodyViewport.SetActive(false);
        bool optionsShown=false;foreach(var b in options)optionsShown|=b.gameObject.activeSelf;
        var rect=(RectTransform)dashboard.transform;rect.anchorMax=new Vector2(optionsShown?.62f:.96f,.83f);
        for(int i=0;i<4;i++){cardValues[i].fontSizeMax=optionsShown?21:25;cardValues[i].fontSizeMin=optionsShown?17:20;}
        if(page==3)
        {
            Card(0,"EXPLORA","WASD · Moverte\nRatón · Mirar\nE · Interactuar al apuntar","server");
            Card(1,"TU TABLET","TAB · Sacar / guardar\nF1 · Activar el cursor\nESC · Guardar y seguir","help");
            Card(2,"COORDINA","F2 · Chat\nF3 · Equipo\nLa voz y los mensajes siguen disponibles.","mic");
            Card(3,MyRole==RoleType.Admin?"ADMINISTRADOR":"PENTESTER",MyRole==RoleType.Admin?"Revisa el ticket. Contén y recupera el servicio. Tu compañero verifica.":"Analiza evidencias. Envía el reporte. Verifica la recuperación.","safe");
            return;
        }
        if(page==1)
        {
            if(m.IsPhishing&&m.CurrentStep>=2){Card(0,"REPORTE DE PHISHING",TicketRules.Code(m.IncidentNumber,m.Ticket.Version)+" / "+m.Definition.serverId+"\n"+FieldUI.State(m),"ticket");Card(1,"EVIDENCIAS","Remitente ajeno, enlace falso, urgencia y solicitud de credenciales.","mail");Card(2,"ACCIÓN RECOMENDADA","Revocar sesiones y recuperar el acceso por un canal verificado.","safe");Card(3,"RESPONSABLE","Pentester: reporte enviado.\nAdministrador: respuesta.\nPentester: verificación final.","history");}
            else{Card(0,"SIN TICKETS TODAVÍA","Los hallazgos aparecerán aquí cuando el Pentester envíe su reporte.","ticket");Card(1,"ESTADO","En análisis. La operación aún no está resuelta.","scan");Card(2,"PENTESTER","Inspecciona las evidencias y prepara el diagnóstico.","request");Card(3,"ADMINISTRADOR","Espera el reporte antes de aplicar la respuesta.","safe");}
            return;
        }
        m.TryGetStep(out var active);bool own=active!=null&&active.authorizedRole==MyRole;
        Card(0,m.IsPhishing?"PHISHING":"SQL INJECTION",m.Definition.serverId+" / "+FieldUI.State(m)+"\nRiesgo: "+(m.Ticket.Version>0?TicketRules.SeverityName(m.Ticket.Severity)+" (reportado)":m.IsPhishing&&m.CurrentStep>0?"Alto · evidencias confirmadas":"por determinar"),m.IsPhishing?"mail":"database");
        Card(1,"OBJETIVO ACTUAL",active==null?"Esperando al equipo.":own?active.objective+(m.CurrentStep==5&&!m.IsPhishing?"\nUsar parámetros separa los datos escritos de las instrucciones.":""):"Tu compañero está completando: "+active.objective,"scan");
        Card(2,"COMPAÑERO / "+(MyRole==RoleType.Admin?"PENTESTER":"ADMIN"),m.TeamReady?(own?"En línea · espera tu resultado.":m.Operating?"En línea · acción en curso.":"En línea · trabajando en el objetivo."):"Sin conexión · esperando al equipo.","connection");
        Card(3,own?"TU ACCIÓN":"COOPERACIÓN",own?(showIdentifier?"Apunta al servidor, confirma su ID y comienza el análisis.":m.Operating?"Permanece junto a tu estación hasta completar el progreso.":"Elige una respuesta y confirma. Puedes consultar una pista."):"Puedes leer tickets e historial, hablar o escribir al equipo.","help");
    }
    void Card(int i,string heading,string value,string icon){cardTitles[i].text=heading;cardValues[i].text=value;cardIcons[i].sprite=Resources.Load<Sprite>("FieldUI/"+icon)??CyberIncidentUI.Sprite(icon);}
}

