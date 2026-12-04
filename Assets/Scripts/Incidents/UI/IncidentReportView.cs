using TMPro;
using UnityEngine;

public sealed class IncidentReportView : MonoBehaviour
{
    private readonly TMP_Text[] headings = new TMP_Text[6];
    private readonly TMP_Text[] values = new TMP_Text[6];
    private readonly GameObject[] rows = new GameObject[6];

    public void Build()
    {
        for (int i = 0; i < rows.Length; i++)
        {
            float top = 1f - i * .166f;
            rows[i] = FieldUI.Panel(transform, "Report row " + i, 0, top - .145f, 1, top);
            MinimalTechUI.Solid(rows[i].GetComponent<UnityEngine.UI.Image>(), MinimalTechUI.Surface, false);
            headings[i] = FieldUI.Text(rows[i].transform, "Label", "", 18, .02f, .10f, .29f, .90f);
            headings[i].font = MinimalTechUI.Font;
            headings[i].color = MinimalTechUI.Secondary;
            headings[i].alignment = TextAlignmentOptions.Center;
            values[i] = FieldUI.Text(rows[i].transform, "Value", "", 23, .32f, .10f, .98f, .90f);
            values[i].font = MinimalTechUI.Font;
        }
    }

    public void PresentTicket(string incident, string server, string priority, string state, string sender, string recommendation)
    {
        string[] labels = { "ESTADO", "REMITENTE", "INCIDENTE / SERVIDOR", "ACCIÓN RECOMENDADA" };
        string[] content = { state + " · Prioridad " + priority, sender, incident + " · " + server, recommendation };
        Present(labels, content);
    }

    private void Present(string[] labels, string[] content)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].SetActive(i < content.Length);
            if (i >= content.Length) continue;
            float top = 1f - i / (float)content.Length;
            MinimalTechUI.Bounds((RectTransform)rows[i].transform, 0, top - 1f / content.Length + .02f, 1, top);
            headings[i].text = labels[i];
            values[i].text = content[i];
            values[i].color = MinimalTechUI.Text;
        }
    }

    public void Refresh(CooperativeIncident mission, bool ticket)
    {
        if (!ticket) { Present(IncidentReportText.Headings, IncidentReportText.Sections(mission, false)); return; }
        string state = mission.Phase == MissionPhase.Complete ? "Resuelto" :
            mission.TicketState == TicketStatus.Returned ? "Rechazado · corregir" :
            mission.TicketState == TicketStatus.Accepted ? (mission.CurrentStep >= 4 ? "En contención" : "Aceptado") : "Pendiente";
        PresentTicket(mission.IsPhishing ? "Phishing" : "SQL Injection",
            mission.Definition.serverId, TicketRules.SeverityName(mission.Ticket.Severity),
            state, "Pentester", TicketRules.RecommendationName(mission.Ticket.Recommendation));
    }
}
