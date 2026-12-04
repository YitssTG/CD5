using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CyberDefense.UI;
public partial class RoleTerminalUI
{
    GameObject dashboard,ticketMeta;MinigameArtCatalog tabletArt;TMP_Text[] cardTitles=new TMP_Text[4],cardValues=new TMP_Text[4];Image[] cardIcons=new Image[4],operationSteps;TMP_Text deviceStatus,metadata,foot;float tabChangedAt;
    private readonly RectTransform[] dashboardCards = new RectTransform[4];
    private GameObject tutorialControls, ticketBadge;
    private TMP_Text tutorialRole;
    private int seenTicketVersion;
    private int seenTicketIncident = -1;

    private void BuildDesign()
    {
        panel.AddComponent<RectMask2D>();
        MinimalTechUI.Solid(panel.GetComponent<Image>(), MinimalTechUI.Background, false);
        MinimalTechUI.Bounds(title.rectTransform, .04f, .94f, .68f, .995f);
        FieldUI.FitText(title, 27, 23);
        title.alignment = TextAlignmentOptions.Center;
        deviceStatus = FieldUI.Text(panel.transform, "Device state", "", 18, .71f, .94f, .90f, .995f);
        deviceStatus.alignment = TextAlignmentOptions.Center;
        string[] icons = { "server", "ticket", "history", "help" };
        for (int i = 0; i < tabs.Length; i++)
        {
            FieldUI.Icon(tabs[i].transform, icons[i], .06f, .24f, .14f, .76f);
            var label = tabs[i].GetComponentInChildren<TMP_Text>();
            MinimalTechUI.Bounds(label.rectTransform, .16f, 0, .94f, 1);
        }
        ticketBadge = FieldUI.Panel(tabs[1].transform, "New ticket", .89f, .65f, .94f, .84f, MinimalTechUI.Warning);
        ticketBadge.GetComponent<Image>().raycastTarget = false;
        ticketBadge.SetActive(false);
        dashboard = FieldUI.Panel(panel.transform, "Visual dashboard", .04f, .32f, .96f, .83f, MinimalTechUI.Background);
        dashboard.GetComponent<Image>().raycastTarget = false;
        string[] names = { "Situation", "Objective", "Team", "Evidence" };
        for (int i = 0; i < 4; i++)
        {
            var card = FieldUI.Panel(dashboard.transform, names[i], 0, 0, 1, 1);
            MinimalTechUI.Solid(card.GetComponent<Image>(), MinimalTechUI.Surface);
            card.GetComponent<Image>().raycastTarget = false;
            dashboardCards[i] = (RectTransform)card.transform;
            cardIcons[i] = FieldUI.Icon(card.transform, icons[i], .025f, .73f, .075f, .93f);
            cardTitles[i] = FieldUI.Text(card.transform, "Heading", "", 18, .09f, .73f, .95f, .94f);
            cardTitles[i].alignment = TextAlignmentOptions.Center;
            cardValues[i] = FieldUI.Text(card.transform, "Value", "", 26, .035f, .08f, .965f, .68f);
            cardValues[i].alignment = TextAlignmentOptions.MidlineLeft;
        }
        LayoutDashboard();
        ticketMeta = FieldUI.Panel(panel.transform, "Ticket metadata", .04f, .75f, .96f, .83f);
        MinimalTechUI.Solid(ticketMeta.GetComponent<Image>(), MinimalTechUI.Surface);
        metadata = FieldUI.Text(ticketMeta.transform, "Ticket code", "", 28, .025f, .08f, .975f, .92f, MinimalTechUI.Accent, true);
        metadata.alignment = TextAlignmentOptions.Center;
        operationSteps = new Image[7];
        for (int i = 0; i < 7; i++)
            operationSteps[i] = FieldUI.Panel(panel.transform, "Operation step " + i,
                .04f + i * .132f, .252f, .165f + i * .132f, .258f).GetComponent<Image>();
        foot = FieldUI.Text(panel.transform, "Device footer", "TAB  Guardar     F1  Cursor     F2  Chat     F3  Equipo",
            19, .04f, .005f, .96f, .065f, MinimalTechUI.Secondary);
        foot.alignment = TextAlignmentOptions.Center;
        foot.textWrappingMode = TextWrappingModes.NoWrap;
        MinimalTechUI.Solid(form.GetComponent<Image>(), MinimalTechUI.Surface);
        MinimalTechUI.Solid(bodyViewport.GetComponent<Image>(), MinimalTechUI.Surface);
        MinimalTechUI.Solid(identifier.GetComponent<Image>(), MinimalTechUI.Surface);
        MinimalTechUI.Solid(comment.GetComponent<Image>(), MinimalTechUI.Background);
        BuildControlReference();
        MinimalTechUI.Apply(panel.transform, true);
        Transform[] games = { memoryView.transform, bruteView.transform, sqlView.transform, mailView.transform,
            ipRoot.transform, traceRoot.transform, routingRoot.transform, circuitRoot.transform };
        foreach (var button in panel.GetComponentsInChildren<Button>(true))
            if (!System.Array.Exists(games, game => button.transform.IsChildOf(game)))
                MinimalTechUI.Button(button, button == primary);
        foreach (var text in panel.GetComponentsInChildren<TMP_Text>(true))
            if (!System.Array.Exists(games, game => text.transform.IsChildOf(game)))
                text.color = MinimalTechUI.Text;
        metadata.font = Resources.Load<TMP_FontAsset>("FieldTerminalMono") ?? MinimalTechUI.Font;
        title.color = MinimalTechUI.Accent;
        foot.color = MinimalTechUI.Secondary;
        MinimalTechUI.Button(primary, true);
        body.font = MinimalTechUI.Font;
        body.fontSize = 24;
        body.color = MinimalTechUI.Text;
        error.color = MinimalTechUI.Error;
        progress.color = MinimalTechUI.Accent;
    }

    private void LayoutDashboard()
    {
        MinimalTechUI.Bounds(dashboardCards[0], 0, .80f, 1, 1);
        MinimalTechUI.Bounds(dashboardCards[1], 0, .26f, .64f, .76f);
        MinimalTechUI.Bounds(dashboardCards[2], .67f, .26f, 1, .76f);
        MinimalTechUI.Bounds(dashboardCards[3], 0, 0, 1, .22f);
        foreach (int i in new[] { 0, 3 })
        {
            MinimalTechUI.Bounds(cardTitles[i].rectTransform, .08f, .08f, .32f, .92f);
            MinimalTechUI.Bounds(cardValues[i].rectTransform, .34f, .08f, .97f, .92f);
            MinimalTechUI.Bounds(cardIcons[i].rectTransform, .025f, .25f, .06f, .75f);
        }
    }

    private void BuildControlReference()
    {
        tutorialControls = FieldUI.Panel(panel.transform, "Control reference", .04f, .32f, .96f, .83f, MinimalTechUI.Background);
        string[] keys = { "W A S D", "RATÓN", "E", "TAB / F1", "F2 / F3", "ESC" };
        string[] descriptions = { "Moverte", "Mirar", "Interactuar al apuntar", "Tablet / Cursor", "Chat / Equipo", "Guardar y volver" };
        for (int i = 0; i < keys.Length; i++)
        {
            float top = .98f - i * .135f;
            var row = FieldUI.Panel(tutorialControls.transform, "Control " + i, 0, top - .115f, 1, top);
            MinimalTechUI.Solid(row.GetComponent<Image>(), MinimalTechUI.Surface, false);
            FieldUI.Text(row.transform, "Keycap", keys[i], 22, .025f, .10f, .28f, .90f, MinimalTechUI.Accent, true).alignment = TextAlignmentOptions.Center;
            FieldUI.Text(row.transform, "Control label", descriptions[i], 23, .32f, .10f, .97f, .90f).alignment = TextAlignmentOptions.MidlineLeft;
        }
        tutorialRole = FieldUI.Text(tutorialControls.transform, "Role reference", "", 22, .025f, .01f, .975f, .15f);
        tutorialControls.SetActive(false);
    }

    void ApplyDesign(CooperativeIncident m,bool sqlVisible,bool mailVisible,bool ipVisible,bool traceVisible,bool routingVisible)
    {
        bool hidePanels=ipVisible||routingVisible;
        if (sqlVisible || mailVisible || ipVisible || traceVisible || routingVisible)
            detailsButton.gameObject.SetActive(false);
        foot.gameObject.SetActive(!sqlVisible&&!mailVisible&&!hidePanels&&!traceVisible);
        bool done=m.Phase==MissionPhase.Complete;
        deviceStatus.text=FieldUI.State(m);
        deviceStatus.color=done?MinimalTechUI.Success:MinimalTechUI.Secondary;
        if (seenTicketIncident != m.IncidentNumber) { seenTicketIncident = m.IncidentNumber; seenTicketVersion = 0; }
        if (page == 1) seenTicketVersion = m.Ticket.Version;
        ticketBadge.SetActive(m.Ticket.Version > seenTicketVersion && m.TicketState == TicketStatus.Submitted);
        tutorialControls.SetActive(page == 3 && !showDetails);
        tutorialRole.text = MyRole == RoleType.Admin ? "ADMIN · Revisa, contiene y recupera." : "PENTESTER · Investiga, reporta y verifica.";
        title.text="CYBERDEFENSE OS / "+(MyRole==RoleType.Admin?"ADMIN":"PENTESTER")+" / "+m.Definition.serverId;
        panel.GetComponent<Image>().color=MinimalTechUI.Background;
        for (int i = 0; i < tabs.Length; i++)
        {
            var colors = tabs[i].colors;
            colors.normalColor = i == page ? MinimalTechUI.Border : MinimalTechUI.Surface;
            colors.selectedColor = colors.normalColor;
            tabs[i].colors = colors;
            tabs[i].GetComponentInChildren<TMP_Text>().color = i == page ? MinimalTechUI.Accent : MinimalTechUI.Secondary;
        }
        for(int i=0;i<operationSteps.Length;i++){operationSteps[i].gameObject.SetActive(!hidePanels&&!traceVisible&&i<m.StepCount&&!sqlVisible&&!mailVisible);operationSteps[i].color=i<m.CurrentStep?MinimalTechUI.Success:i==m.CurrentStep?MinimalTechUI.Accent:MinimalTechUI.Border;}
        bool visual=!hidePanels&&!traceVisible&&!sqlVisible&&!mailVisible&&!showForm&&!showReport&&(page==0||page==3||page==1);
        dashboard.SetActive(visual);ticketMeta.SetActive(!hidePanels&&page==1&&!showForm&&m.Ticket.Version>0&&!showDetails);
        if(showReport&&!hidePanels){var rr=(RectTransform)reportView.transform;rr.anchorMin=new Vector2(.04f,.34f);rr.anchorMax=new Vector2(.96f,page==1?.71f:.83f);}
        if (page == 1 && m.Ticket.Version > 0)
        {
            metadata.text = TicketRules.Code(m.IncidentNumber, m.Ticket.Version) + "    ·    " + TicketVisualState(m);
            metadata.color = MinimalTechUI.Accent;
        }
        if(!visual)return;
        bodyViewport.SetActive((page == 0 || page == 3) && showDetails);
        dashboard.SetActive(page != 3 && !((page == 0 || page == 3) && showDetails));
        if ((page == 0 || page == 3) && showDetails) return;
        bool optionsShown=false;foreach(var b in options)optionsShown|=b.gameObject.activeSelf;
        var rect=(RectTransform)dashboard.transform;rect.anchorMax=new Vector2(optionsShown?.62f:.96f,page == 1 && m.Ticket.Version > 0 ? .72f : .83f);
        for(int i=0;i<4;i++){cardValues[i].fontSizeMax=optionsShown?21:25;cardValues[i].fontSizeMin=optionsShown?17:20;}
        if (page == 3) return;
        if(page==1)
        {
            bool exists = m.IsPhishing ? m.CurrentStep >= 2 : m.Ticket.Version > 0;
            Card(0, exists ? "INCIDENTE" : "SIN TICKETS", (m.IsPhishing ? "Phishing" : "SQL Injection")+" · "+m.Definition.serverId, "ticket");
            Card(1, "PRIORIDAD", exists ? m.IsPhishing ? "Alta" : TicketRules.SeverityName(m.Ticket.Severity) : "En análisis", "alert");
            Card(2, "ESTADO", exists ? m.IsPhishing ? FieldUI.State(m) : TicketStateName(m.TicketState) : "Espera el reporte del Pentester.", "history");
            Card(3, "REMITENTE", exists ? "Pentester · consulta el reporte." : "Pentester · investigando", "connection");
            return;
        }
        if (page == 0)
        {
            m.TryGetStep(out var step);
            string objective = m.Phase == MissionPhase.Tutorial ? "Completa el tutorial y confirma preparado." :
                m.ParallelSqlMode ? ParallelObjective(m, MyRole) :
                step == null ? "Espera al equipo." :
                step.authorizedRole == MyRole ? step.objective : "Espera el resultado del compañero.";
            string partner = m.ParallelSqlMode ? ParallelPartner(m, MyRole) :
                !m.TeamReady ? "Esperando conexión y preparación." :
                step != null && step.authorizedRole != MyRole ? step.objective : "En línea · espera tu resultado.";
            string available = primary.gameObject.activeSelf ? primary.GetComponentInChildren<TMP_Text>().text : "Consulta el objetivo.";
            if (primary.gameObject.activeSelf && !primary.interactable)
                available = !m.TeamReady ? "Espera al equipo." :
                    !m.IsNear(m.Runner.LocalPlayer, MyRole, out _) ? "Acércate a tu estación." :
                    m.Operating ? "Acción en curso." : "Completa la selección o espera el reintento.";
            Card(0, m.IsPhishing ? "PHISHING" : "SQL INJECTION", m.Definition.serverId+" · "+FieldUI.State(m), "server");
            Card(1, "TU OBJETIVO", objective, "scan");
            Card(2, "COMPAÑERO", partner, "connection");
            Card(3, "SIGUIENTE ACCIÓN", available, "help");
            return;
        }
    }
    private static string TicketVisualState(CooperativeIncident m)
    {
        if (m.Phase == MissionPhase.Complete) return "RESUELTO";
        if (m.TicketState == TicketStatus.Returned) return "RECHAZADO · CORREGIR";
        if (m.TicketState == TicketStatus.Accepted)
            return m.CurrentStep >= 4 ? "EN CONTENCIÓN" : "ACEPTADO";
        return m.Ticket.Version > 0 ? "PENDIENTE DE REVISIÓN" : "EN INVESTIGACIÓN";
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

