using AvocadoShark;
using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace CyberDefense.UI
{
    public partial class CyberFrontEnd
    {
        Camera briefingCamera;
        void Roles()
        {
            var connection=FusionConnection.Instance;
            string room=connection?.Runner!=null?FusionConnection.RoomTitle(connection.Runner.SessionInfo):"Conectando";
            Heading("SALA / "+room,"Selecciona tu especialidad");content.Find("Eyebrow").GetComponent<TMP_Text>().richText=false;
            var players=Text(content,"Players","Conectando operadores…",18,0,.70f,.43f,.79f,Muted);
            var code=Text(content,"RoomCode","CÓDIGO: "+connection?.CurrentRoomCode,18,.44f,.70f,.80f,.79f,Cyan);
            Button("CopyCode","Copiar código",content,.81f,.705f,1,.78f,()=>{GUIUtility.systemCopyBuffer=connection.CurrentRoomCode;code.text=connection.CurrentRoomCode+" · Copiado";});
            var admin=RoleCard("Admin",RoleType.Admin,"ADMINISTRADOR","Monitorea y repara los sistemas afectados.","safe",Cyan,0);
            var pentester=RoleCard("Pentester",RoleType.Pentester,"PENTESTER","Investiga amenazas y reporta vulnerabilidades.","scan",Amber,.51f);
            notice=Text(content,"TeamStatus","Elige un rol para confirmar tu participación.",18,0,.14f,1,.25f,Muted);
            var ready=Button("Ready","CONFIRMAR ROL",content,0,.02f,.40f,.12f,()=>{
                if(CooperativeIncident.Instance.Phase==MissionPhase.Tutorial){reviewingRoles=false;Show(5);return;}
                var r=RoleManager.Instance;bool wasReady=r.LocalRole==RoleType.Admin?r.AdminReady:r.PentesterReady;
                if(wasReady)r.RequestRole(r.LocalRole);else r.RequestReady();
            },true);
            Button("LeaveRoom","Salir de sala",content,.42f,.02f,.66f,.12f,()=>FusionConnection.Instance?.ReturnToMenu());
            refresh=()=>{
                var r=RoleManager.Instance;if(r==null||!r.IsOnline){ready.interactable=admin.interactable=pentester.interactable=false;return;}
                players.text=$"{r.ActivePlayerCount}/2 operadores conectados";
                UpdateRoleCard(admin,RoleType.Admin,r.AdminPlayer,r.AdminReady,r);
                UpdateRoleCard(pentester,RoleType.Pentester,r.PentesterPlayer,r.PentesterReady,r);
                bool isReady=r.LocalRole==RoleType.Admin?r.AdminReady:r.LocalRole==RoleType.Pentester&&r.PentesterReady;
                ready.interactable=r.LocalRole!=RoleType.SinAsignar;
                ready.GetComponentInChildren<TMP_Text>().text=isReady?"CANCELAR LISTO":"CONFIRMAR ROL";
                notice.text=r.LocalErrorMessage??(isReady?"Listo. Esperando al compañero…":"Elige un rol para confirmar tu participación.");
                if(CooperativeIncident.Instance.Phase==MissionPhase.Tutorial){admin.interactable=pentester.interactable=false;ready.interactable=true;ready.GetComponentInChildren<TMP_Text>().text="VER INFORME";notice.text="Equipo confirmado. Revisa el informe de misión.";}
            };refresh();
        }
        Button RoleCard(string name,RoleType role,string title,string description,string icon,Color color,float x)
        {
            var b=Button(name,"",content,x,.29f,x+.49f,.68f,()=>{RoleManager.Instance?.ClearLocalError();RoleManager.Instance?.RequestRole(role);});
            CyberIncidentUI.Icon(b.transform,icon,new Vector2(.055f,.70f),new Vector2(.15f,.92f),color);
            Text(b.transform,"RoleName",title,25,.055f,.50f,.945f,.70f,color);
            Text(b.transform,"Description",description,18,.055f,.22f,.945f,.48f,Muted);
            Text(b.transform,"Availability","Disponible",16,.055f,.05f,.945f,.20f,color);
            return b;
        }
        void UpdateRoleCard(Button button,RoleType role,PlayerRef assigned,bool isReady,RoleManager r)
        {
            bool local=assigned==r.LocalPlayerRef,free=assigned==PlayerRef.None;
            button.interactable=free||local;
            button.image.sprite=Resources.Load<Sprite>("ReferenceUI/"+(local?"selected":"button"));
            if(button.image.sprite==null)button.image.sprite=Resources.Load<Sprite>("ReferenceUI/button");
            button.transform.Find("Availability").GetComponent<TMP_Text>().text=local?(isReady?"● Seleccionado · Listo":"● Seleccionado"):free?"Disponible":isReady?"Compañero · Listo":"Ocupado por tu compañero";
        }
        void UpdateLobbyCamera(bool show)
        {
            if(briefingCamera==null && show)
            {
                var server=FindFirstObjectByType<ServidorRed>();if(server==null)return;
                var go=new GameObject("Lobby server camera",typeof(Camera));go.transform.SetParent(transform);
                briefingCamera=go.GetComponent<Camera>();if(Camera.main!=null)briefingCamera.CopyFrom(Camera.main);
                briefingCamera.targetTexture=null;briefingCamera.depth=5;briefingCamera.fieldOfView=55;
                var target=server.transform.position+Vector3.up*1.2f;go.transform.position=target+new Vector3(5,1.3f,6);go.transform.LookAt(target);
            }
            if(briefingCamera!=null)briefingCamera.enabled=show;
        }
    }
}
