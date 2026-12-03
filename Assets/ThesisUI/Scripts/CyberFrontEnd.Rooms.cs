using System.Linq;
using AvocadoShark;
using TMPro;
using UnityEngine;
namespace CyberDefense.UI
{
    public partial class CyberFrontEnd
    {
        string roomName="Operación Alfa", roomCode="", roomPassword="";
        bool joinMode; int roomOffset;
        void Rooms()
        {
            Heading("CONEXIÓN MULTIJUGADOR", "Operaciones disponibles");
            var left=Panel(content,"PublicRooms",new Vector2(0,.08f),new Vector2(.49f,.74f));
            Text(left.transform,"Title","SALAS EN VIVO",18,.055f,.84f,.94f,.94f,White);
            var rows=Rect("SessionRows",left.transform,new Vector2(.055f,.35f),new Vector2(.945f,.81f));
            var status=Text(left.transform,"NetworkStatus","Conectando…",14,.055f,.27f,.94f,.34f,Muted);
            Button("Refresh","Actualizar",left.transform,.055f,.13f,.46f,.25f,()=>FusionConnection.Instance?.RefreshRoomList());
            var next=Button("NextRooms","Más salas ›",left.transform,.51f,.13f,.945f,.25f,()=>{roomOffset+=4;Show(3);});
            Button("JoinByCode",joinMode?"+ Crear una operación":"Unirse con código",left.transform,.055f,.005f,.945f,.115f,()=>{joinMode=!joinMode;Show(3);});
            var right=Panel(content,"Operation",new Vector2(.51f,.08f),new Vector2(1,.74f));
            Text(right.transform,"Title",joinMode?"Unirse a operación":"Crear operación",25,.055f,.83f,.945f,.96f,White);
            Text(right.transform,"RoomLabel",joinMode?"CÓDIGO COMPARTIDO POR TU EQUIPO":"NOMBRE DE LA SALA",14,.055f,.73f,.945f,.82f,Muted);
            var room=Input(right.transform,"RoomName",joinMode?roomCode:roomName,joinMode?"CD-12AB34CD":"Operación Alfa",.055f,.59f,.945f,.72f,32);
            room.onValueChanged.AddListener(v=>{if(joinMode)roomCode=v;else roomName=v;});
            Text(right.transform,"PasswordLabel","CLAVE (OPCIONAL)",14,.055f,.51f,.945f,.59f,Muted);
            var password=Input(right.transform,"RoomPassword",roomPassword,"Sin clave",.055f,.39f,.945f,.51f,24);
            password.contentType=TMP_InputField.ContentType.Password;password.onValueChanged.AddListener(v=>roomPassword=v);
            notice=Text(right.transform,"Status",joinMode?"Pega el código. No necesitas esperar a la lista.":"Al crear recibirás un código para invitar a tu compañero.",15,.055f,.27f,.945f,.39f,Muted);
            var submit=Button("Connect",joinMode?"UNIRSE":"CREAR SALA",right.transform,.055f,.14f,.945f,.26f,()=>{
                var c=FusionConnection.Instance;
                if(c==null||!c.LobbyReady||c.ConnectionBusy)return;
                if(joinMode)
                {
                    string code=FusionConnection.NormalizeRoomCode(roomCode);
                    var match=c.AvailableSessions.FirstOrDefault(s=>s.Name==(code??roomCode.Trim()));
                    if(code==null&&match!=null)code=match.Name; // Existing rooms from the original menu remain joinable.
                    if(code==null){notice.text="Usa el código de 8 caracteres, por ejemplo CD-12AB34CD.";room.ActivateInputField();return;}
                    if(match!=null)
                    {
                        if(!match.IsOpen||match.PlayerCount>=match.MaxPlayers){notice.text="La sala está completa o ya cerró.";return;}
                        string key=match.Properties.TryGetValue("password",out var p)?(string)p:"";
                        if(!string.IsNullOrEmpty(key)&&key!=roomPassword){notice.text="Revisa la clave de la sala.";return;}
                    }
                    PlayerPrefs.SetInt("has_pass",string.IsNullOrEmpty(roomPassword)?0:1);
                    c.JoinRoom(code,roomPassword);
                }
                else
                {
                    if(string.IsNullOrWhiteSpace(roomName)){notice.text="Ponle un nombre a tu operación.";room.ActivateInputField();return;}
                    PlayerPrefs.SetInt("has_pass",string.IsNullOrEmpty(roomPassword)?0:1);
                    c.CreateOperation(roomName,roomPassword);
                }
                notice.text=joinMode?"Entrando a la sala…":"Creando sala y preparando tu código…";
                submitPending=true;
            },true);
            Button("Back","‹ Volver",right.transform,.055f,.005f,.945f,.125f,()=>Show(2));
            int version=-1;bool previousSnapshot=false;float began=Time.unscaledTime;submitPending=false;
            refresh=()=>{
                var c=FusionConnection.Instance;if(c==null)return;
                submit.interactable=c.LobbyReady&&!c.ConnectionBusy;
                submit.GetComponentInChildren<TMP_Text>().text=submitPending?"CONECTANDO…":!c.LobbyReady?"CONECTANDO…":joinMode?"UNIRSE":"CREAR SALA";
                status.text=!c.LobbyReady?"Conectando"+new string('.',1+(int)(Time.unscaledTime*2)%3):!c.HasSessionSnapshot?"Buscando operaciones…":$"● En vivo · {c.AvailableSessions.Count} salas · América";
                status.color=c.LobbyReady?Green:Muted;
                if(!c.LobbyReady&&Time.unscaledTime-began>12)status.text="La conexión tarda. Comprueba tu Internet.";
                if(version==c.SessionListVersion&&previousSnapshot==c.HasSessionSnapshot)return;
                version=c.SessionListVersion;previousSnapshot=c.HasSessionSnapshot;
                foreach(Transform child in rows.transform){child.gameObject.SetActive(false);Destroy(child.gameObject);}
                if(roomOffset>=c.AvailableSessions.Count)roomOffset=0;
                next.interactable=c.AvailableSessions.Count>4;
                if(c.AvailableSessions.Count==0)Text(rows.transform,"Empty",c.HasSessionSnapshot?"Tu próxima operación empieza aquí.\nCrea una sala o pega un código.":"Buscando equipos disponibles…\nLas salas aparecerán automáticamente.",18,0,.1f,1,.95f,Muted);
                int index=0;foreach(var session in c.AvailableSessions.Skip(roomOffset).Take(4))
                {
                    string code=session.Name;bool available=session.IsOpen&&session.PlayerCount<session.MaxPlayers;
                    var b=Button("Session"+index,$"{FusionConnection.RoomTitle(session)}   {session.PlayerCount}/{session.MaxPlayers}\n{code}  ·  {(available?"Unirse ›":"Completa")}",rows.transform,0,.76f-index*.25f,1,.98f-index*.25f,()=>{joinMode=true;roomCode=code;Show(3);});
                    var label=b.GetComponentInChildren<TMP_Text>();label.richText=false;label.fontSize=16;b.interactable=available;index++;
                }
            };
            FusionConnection.Instance?.ConnectToRunner();refresh();
        }
        bool submitPending;
    }
}
