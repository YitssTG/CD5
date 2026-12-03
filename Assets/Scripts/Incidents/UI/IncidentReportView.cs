using TMPro;
using UnityEngine;

public sealed class IncidentReportView : MonoBehaviour
{
    private TMP_Text[] values=new TMP_Text[4];
    public void Build()
    {
        string[] icons={"alert","scan","safe","check"};
        for(int i=0;i<4;i++)
        {
            float x=i%2*.51f,y=i<2?.52f:0;
            var card=FieldUI.Panel(transform,IncidentReportText.Headings[i],x,y,x+.49f,y+.48f);
            CyberIncidentUI.Icon(card.transform,icons[i],new Vector2(.04f,.7f),new Vector2(.14f,.94f));
            FieldUI.Text(card.transform,"Heading",IncidentReportText.Headings[i],25,.18f,.70f,.95f,.94f,FieldUI.Cyan);
            values[i]=FieldUI.Text(card.transform,"Description","",24,.05f,.06f,.95f,.67f);
        }
    }
    public void Refresh(CooperativeIncident mission,bool ticket)
    {var sections=IncidentReportText.Sections(mission,ticket);for(int i=0;i<4;i++)values[i].text=sections[i];}
}
