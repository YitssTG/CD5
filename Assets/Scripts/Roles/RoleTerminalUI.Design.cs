using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CyberDefense.UI;
public partial class RoleTerminalUI
{
    GameObject dashboard,ticketMeta;MinigameArtCatalog tabletArt;TMP_Text[] cardTitles=new TMP_Text[4],cardValues=new TMP_Text[4];Image[] cardIcons=new Image[4],operationSteps;TMP_Text deviceStatus,metadata,foot;float tabChangedAt;
    private void BuildDesign()
    {
        tabletArt=MinigameArtCatalog.Load();
        panel.AddComponent<RectMask2D>();
        if(tabletArt!=null&&tabletArt.panelTechA!=null)
            MinigameUiFx.ApplySprite(panel,tabletArt.panelTechA,Color.white,true);
        else {panel.GetComponent<Image>().sprite=Resources.Load<Sprite>("ReferenceUI/fill");panel.GetComponent<Image>().color=tabletArt!=null&&tabletArt.panelTechA!=null?Color.white:FieldUI.Bg;}
        FieldUI.Icon(panel.transform,"safe",.025f,.94f,.065f,.995f);
        title.rectTransform.anchorMin=new Vector2(.08f,.94f);title.rectTransform.anchorMax=new Vector2(.72f,.995f);FieldUI.FitText(title,25,20);title.alignment=TextAlignmentOptions.Center;
        deviceStatus=FieldUI.Text(panel.transform,"Device state","",17,.73f,.945f,.92f,.99f,FieldUI.Red,true);deviceStatus.alignment=TextAlignmentOptions.Center;
        string[] icons={"server","ticket","history","help"};for(int i=0;i<tabs.Length;i++){FieldUI.Icon(tabs[i].transform,icons[i],.035f,.15f,.16f,.85f);var label=tabs[i].GetComponentInChildren<TMP_Text>();label.rectTransform.anchorMin=new Vector2(.18f,0);label.rectTransform.anchorMax=Vector2.one;}
        dashboard=FieldUI.Panel(panel.transform,"Visual dashboard",.04f,.32f,.96f,.83f,FieldUI.Bg);dashboard.GetComponent<Image>().raycastTarget=false;if(tabletArt!=null&&tabletArt.panelTechB!=null)MinigameUiFx.ApplySprite(dashboard,tabletArt.panelTechB,Color.white,true);
        string[] cardNames={"Situation","Objective","Team","Evidence"};for(int i=0;i<4;i++){
            float x=i%2*.51f,y=i<2?.52f:0;var card=FieldUI.Panel(dashboard.transform,cardNames[i],x,y,x+.49f,y+.48f);if(tabletArt!=null&&tabletArt.cardSlate!=null)MinigameUiFx.ApplySprite(card,tabletArt.cardSlate,Color.white,true);
            cardIcons[i]=FieldUI.Icon(card.transform,icons[i],.035f,.74f,.13f,.95f);
            cardTitles[i]=FieldUI.Text(card.transform,"Heading","",23,.17f,.73f,.96f,.95f,FieldUI.Cyan);cardTitles[i].alignment=TextAlignmentOptions.Center;
            cardValues[i]=FieldUI.Text(card.transform,"Value","",24,.04f,.05f,.96f,.70f,FieldUI.White);cardValues[i].alignment=TextAlignmentOptions.TopLeft;
        }
        ticketMeta=FieldUI.Panel(panel.transform,"Ticket metadata",.04f,.73f,.96f,.83f);if(tabletArt!=null&&tabletArt.cardCyan!=null)MinigameUiFx.ApplySprite(ticketMeta,tabletArt.cardCyan,Color.white,true);metadata=FieldUI.Text(ticketMeta.transform,"Metadata","",20,.02f,.05f,.98f,.95f,FieldUI.White,true);
        operationSteps=new Image[7];for(int i=0;i<7;i++)operationSteps[i]=FieldUI.Panel(panel.transform,"Operation step "+i,.04f+i*.132f,.252f,.165f+i*.132f,.26f,FieldUI.PanelColor).GetComponent<Image>();
        // Keep the shortcuts on a single line with a bounded font size.
        foot=FieldUI.Text(panel.transform,"Device footer","TAB Guardar · F1 Cursor · F2 Chat · F3 Equipo",34,.04f,.005f,.96f,.068f,FieldUI.White,true);
        FieldUI.FitText(foot,30,24);
        foot.textWrappingMode=TextWrappingModes.NoWrap;
        foot.overflowMode=TextOverflowModes.Ellipsis;
        foot.alignment=TextAlignmentOptions.Center;
        if(tabletArt!=null&&tabletArt.panelTechB!=null)
        {
            MinigameUiFx.ApplySprite(form,tabletArt.panelTechB,Color.white,true);
            MinigameUiFx.ApplySprite(bodyViewport,tabletArt.panelTechB,Color.white,true);
            bodyViewport.GetComponent<Image>().raycastTarget=true;
        }
        if(tabletArt!=null&&tabletArt.cardSlate!=null)
        {
            MinigameUiFx.ApplySprite(identifier.gameObject,tabletArt.cardSlate,Color.white,true);
            MinigameUiFx.ApplySprite(comment.gameObject,tabletArt.cardSlate,Color.white,true);
        }
        foreach(var b in panel.GetComponentsInChildren<Button>(true))if(!b.transform.IsChildOf(sqlView.transform)&&!b.transform.IsChildOf(mailView.transform)&&!b.transform.IsChildOf(memoryView.transform)&&(bruteView==null||!b.transform.IsChildOf(bruteView.transform))&&(ipRoot==null||!b.transform.IsChildOf(ipRoot.transform))&&(traceRoot==null||!b.transform.IsChildOf(traceRoot.transform))&&(routingRoot==null||!b.transform.IsChildOf(routingRoot.transform))&&(circuitRoot==null||!b.transform.IsChildOf(circuitRoot.transform)))FieldUI.Style(b,b==primary);
    }
    void ApplyDesign(CooperativeIncident m,bool sqlVisible,bool mailVisible,bool ipVisible,bool traceVisible,bool routingVisible)
    {
        bool hidePanels=ipVisible||routingVisible;
        foot.gameObject.SetActive(!sqlVisible&&!mailVisible&&!hidePanels&&!traceVisible);
        bool done=m.Phase==MissionPhase.Complete;deviceStatus.text=FieldUI.State(m);deviceStatus.color=done?FieldUI.Green:FieldUI.Red;
        title.text="CYBERDEFENSE / "+(MyRole==RoleType.Admin?"ADMIN":"PENTESTER")+" / "+m.Definition.serverId;
        panel.GetComponent<Image>().color=tabletArt!=null&&tabletArt.panelTechA!=null?Color.white:FieldUI.Bg;
        for(int i=0;i<tabs.Length;i++){var c=tabs[i].colors;c.normalColor=tabletArt!=null&&tabletArt.cardSlate!=null?(i==page?new Color(.68f,1f,.82f,1f):Color.white):(i==page?FieldUI.Green:FieldUI.PanelColor);tabs[i].colors=c;tabs[i].GetComponentInChildren<TMP_Text>().color=FieldUI.White;foreach(var icon in tabs[i].GetComponentsInChildren<Image>())if(icon!=tabs[i].image)icon.color=i==page?FieldUI.Bg:FieldUI.Cyan;}
        for(int i=0;i<operationSteps.Length;i++){operationSteps[i].gameObject.SetActive(!hidePanels&&!traceVisible&&i<m.StepCount&&!sqlVisible&&!mailVisible);operationSteps[i].color=i<m.CurrentStep?FieldUI.Green:i==m.CurrentStep?FieldUI.Cyan:FieldUI.PanelColor;}
        bool visual=!hidePanels&&!traceVisible&&!sqlVisible&&!mailVisible&&!showForm&&!showReport&&(page==0||page==3||page==1);
        dashboard.SetActive(visual);ticketMeta.SetActive(!hidePanels&&page==1&&showReport&&!showDetails);
        if(showReport&&!hidePanels){var rr=(RectTransform)reportView.transform;rr.anchorMin=new Vector2(.04f,.34f);rr.anchorMax=new Vector2(.96f,page==1?.71f:.83f);}
        if(page==1&&showReport&&!hidePanels){var t=m.Ticket;metadata.text=TicketRules.Code(m.IncidentNumber,t.Version)+" / "+m.Definition.serverId+" / "+FieldUI.State(m)+"\nPrioridad: "+TicketRules.SeverityName(t.Severity)+" · Responsables: Pentester / Administrador";}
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
            else{Card(0,"SIN TICKETS TODAVÍA","Los hallazgos aparecerán aquí cuando el Pentester envíe su reporte.","ticket");Card(1,"ESTADO","En análisis. La operación aún no está resuelta.","scan");Card(2,"PENTESTER","Inspecciona las evidencias y prepara el diagnóstico.","request");Card(3,"ADMINISTRADOR",m.ParallelSqlMode?"Rastrea el servidor en IP Tracker mientras llega el informe.":"Espera el reporte antes de aplicar la respuesta.","safe");}
            return;
        }
        if (m.ParallelSqlMode)
        {
            Card(0,"SQL INJECTION",m.Definition.serverId+" / "+FieldUI.State(m)+"\nPentester "+ParallelProgress(m,RoleType.Pentester)+"/5 · Admin "+ParallelProgress(m,RoleType.Admin)+"/5","database");
            Card(1,"TU OBJETIVO",ParallelObjective(m,MyRole),"scan");
            Card(2,"COMPAÑERO",ParallelPartner(m,MyRole),"connection");
            Card(3,"COOPERACIÓN",m.CurrentStep>=4?(m.IpAccessOpen?"Reporte aceptado e IP localizada. El Admin contiene y recupera; ambos verifican.":"Reporte aceptado. Termina IP Tracker para autorizar la contención."):"Investigación y rastreo avanzan en paralelo. La contención espera el reporte aceptado y la IP.","help");
            return;
        }
        if(m.IsPhishing && m.CurrentStep==1 && !m.TraceNodeLocated)
        {
            Card(0,"PHISHING",m.Definition.serverId+" / enlace sospechoso","mail");
            Card(1,MyRole==RoleType.Pentester?"TU OBJETIVO":"COMPAÑERO",MyRole==RoleType.Pentester?"Completa las tres fases de Signal Trace para localizar el nodo.":"Pentester está rastreando el enlace malicioso.","scan");
            Card(2,"PROGRESO","Signal Trace: fase "+(m.TraceStage+1)+"/3 · choques "+m.TraceCollisions+"\nAdmin: "+(m.CircuitValidated?"Circuit Repair 5x5 completo":m.RoutingValidated?"Circuit Repair en curso":"Network Routing fase "+(m.RoutingPhase+1)+"/5 · "+m.RoutingAttemptsLeft+" intentos"),"connection");
            Card(3,"COOPERACIÓN","Ambos roles trabajan en paralelo. El reporte se habilita al localizar el nodo.","help");
            return;
        }
        m.TryGetStep(out var active);bool own=active!=null&&active.authorizedRole==MyRole;
        Card(0,m.IsPhishing?"PHISHING":"SQL INJECTION",m.Definition.serverId+" / "+FieldUI.State(m)+"\nRiesgo: "+(m.Ticket.Version>0?TicketRules.SeverityName(m.Ticket.Severity)+" (reportado)":m.IsPhishing&&m.CurrentStep>0?"Alto · evidencias confirmadas":"por determinar"),m.IsPhishing?"mail":"database");
        Card(1,"OBJETIVO ACTUAL",active==null?"Esperando al equipo.":own?active.objective+(m.CurrentStep==5&&!m.IsPhishing?"\nUsar parámetros separa los datos escritos de las instrucciones.":""):"Tu compañero está completando: "+active.objective,"scan");
        Card(2,"COMPAÑERO / "+(MyRole==RoleType.Admin?"PENTESTER":"ADMIN"),m.TeamReady?(own?"En línea · espera tu resultado.":m.Operating?"En línea · acción en curso.":"En línea · trabajando en el objetivo."):"Sin conexión · esperando al equipo.","connection");
        Card(3,own?"TU ACCIÓN":"COOPERACIÓN",own?(showIdentifier?"Apunta al servidor, confirma su ID y comienza el análisis.":m.Operating?"Permanece junto a tu estación hasta completar el progreso.":"Elige una respuesta y confirma. Puedes consultar una pista."):"Puedes leer tickets e historial, hablar o escribir al equipo.","help");
    }
    private static int ParallelProgress(CooperativeIncident m, RoleType role)
    {
        if (role == RoleType.Admin) return m.AdminVerifiedSql ? 5 : m.CurrentStep >= 6 ? 4 : m.CurrentStep >= 5 ? 3 : m.TicketState == TicketStatus.Accepted && m.IpAccessOpen ? 2 : m.IpAccessOpen ? 1 : 0;
        return m.PentesterVerifiedSql ? 5 : m.CurrentStep >= 3 ? 4 : m.CurrentStep == 2 ? 3 : m.CurrentStep == 1 ? 2 : m.ServerIdentified ? 1 : 0;
    }
    private static string ParallelObjective(CooperativeIncident m, RoleType role)
    {
        if (role == RoleType.Admin)
        {
            if (!m.IpAccessOpen) return "Localiza el servidor con IP Tracker mientras tu compañero investiga.";
            if (m.CurrentStep < 3) return "Rastreo listo. Prepara la contención y espera el informe.";
            if (m.CurrentStep == 3) return "Abre el ticket, contrasta las evidencias y acepta o devuelve.";
            if (m.CurrentStep == 4) return "Contén el servicio autorizado por el reporte aceptado.";
            if (m.CurrentStep == 5) return "Recupera el servicio mediante Simón Dice.";
            return m.AdminVerifiedSql ? "Acceso comprobado. Espera la prueba técnica." : "Comprueba el acceso legítimo al portal restaurado.";
        }
        if (!m.ServerIdentified) return "Identifica el servidor SRV-01 en tu estación.";
        if (m.CurrentStep == 0) return "Completa Brute Force para acceder al análisis.";
        if (m.CurrentStep == 1) return "Diagnostica las evidencias de SQL Injection.";
        if (m.CurrentStep == 2) return "Redacta o corrige el ticket con tus hallazgos.";
        if (m.CurrentStep < 6) return "Consulta tu ticket y prepara la verificación técnica.";
        return m.PentesterVerifiedSql ? "Prueba técnica registrada. Espera la comprobación del Admin." : "Verifica la respuesta técnica tras la reparación.";
    }
    private static string ParallelPartner(CooperativeIncident m, RoleType role)
    {
        if (!m.TeamReady) return "Sin conexión; la sesión se interrumpe.";
        if (role == RoleType.Pentester) return m.IpAccessOpen ? "Admin: IP localizada. " + (m.TicketState == TicketStatus.Accepted ? "Reporte aceptado." : "Pendiente de revisión del reporte.") : "Admin: rastreo IP pendiente o en curso.";
        return m.TicketState == TicketStatus.Returned ? "Pentester: corrige el ticket devuelto." : m.CurrentStep < 2 ? "Pentester: investiga el servidor y sus evidencias." : m.CurrentStep == 2 ? "Pentester: redacta el ticket." : m.PentesterVerifiedSql ? "Pentester: verificación técnica completada." : "Pentester: reporte enviado; preparará la verificación.";
    }
    void Card(int i,string heading,string value,string icon){cardTitles[i].text=heading;cardValues[i].text=value;cardIcons[i].sprite=Resources.Load<Sprite>("FieldUI/"+icon)??CyberIncidentUI.Sprite(icon);}
}

