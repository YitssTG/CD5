using TMPro;
using UnityEngine;
namespace CyberDefense.UI
{
    public partial class CyberFrontEnd
    {
        void Briefing()
        {
            var m=CooperativeIncident.Instance;
            Heading("INFORME DE MISIÓN / "+(m==null?"001":m.IncidentNumber.ToString("000")),m!=null&&m.IsPhishing?"Un mensaje sospechoso":"Infraestructura comprometida");
            var panel=Panel(content,"MissionBriefing",new Vector2(0,.26f),new Vector2(1,.76f));
            Text(panel.transform,"Alert","● NIVEL DE ALERTA ELEVADO",18,.03f,.80f,.97f,.95f,Amber);
            Text(panel.transform,"Context",m!=null&&m.IsPhishing?"Un correo intenta engañar a un operador. Investiguen las señales y recuperen el acceso seguro.":"Se han detectado anomalías en el centro de datos. Tu equipo deberá investigar los incidentes y restaurar la estabilidad del sistema.",21,.03f,.50f,.97f,.79f,Muted);
            Text(panel.transform,"Steps","<color=#38CDE8>01</color>  Detectar la amenaza\n<color=#38CDE8>02</color>  Compartir el diagnóstico\n<color=#38CDE8>03</color>  Contener y resolver el incidente",22,.03f,.05f,.97f,.47f,White);
            Text(content,"Duration","Duración orientativa: 30–40 minutos · 2 operadores",16,0,.18f,1,.25f,Muted);
            var start=Button("Launch","INICIAR SIMULACIÓN",content,0,.04f,.43f,.14f,()=>CooperativeIncident.Instance.ConfirmTutorial(false),true);
            Button("Back","‹ Volver",content,.45f,.04f,.66f,.14f,()=>{reviewingRoles=true;Show(4);});
            notice=Text(content,"Confirmation","Cada operador debe confirmar que está preparado.",15,0,-.025f,1,.035f,Cyan);
            refresh=()=>{
                var mission=CooperativeIncident.Instance;var r=RoleManager.Instance;if(mission==null||!mission.IsOnline||r==null)return;
                bool ready=r.LocalRole==RoleType.Admin?mission.AdminReady:mission.PentesterReady;
                start.interactable=mission.TeamReady&&!ready&&mission.Phase==MissionPhase.Tutorial;
                start.GetComponentInChildren<TMP_Text>().text=ready?"ESPERANDO AL COMPAÑERO…":"INICIAR SIMULACIÓN";
                notice.text=ready?"Tu confirmación está registrada. Falta la de tu compañero.":"TAB: tablet · F1: interactuar con la tablet · E: estación · ESC: pausa";
            };refresh();
        }
    }
}
