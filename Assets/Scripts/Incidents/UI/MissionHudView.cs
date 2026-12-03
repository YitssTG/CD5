using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Fusion;
using Photon.Voice.Unity;
using AvocadoShark;
public sealed class MissionHudView : MonoBehaviour
{
    GameObject root,prompt,cross,alert; TMP_Text role,objective,stats,session,connection,team,activity,action,alertText; Image[] steps=new Image[7];Image quality,voice;CanvasGroup notification;float until;CooperativeIncident subscribed;
    public void Build(Transform canvas)
    {
        root=FieldUI.Panel(canvas,"Exploration HUD V4",0,0,1,1,new Color(0,0,0,0));root.GetComponent<Image>().raycastTarget=false;
        var left=FieldUI.Panel(root.transform,"Objective",.02f,.77f,.32f,.97f,new Color(.03f,.07f,.12f,.88f));FieldUI.Panel(left.transform,"Accent",0,0,.007f,1,FieldUI.Cyan);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("HUD_OBJECTIVE",left.GetComponent<RectTransform>());
        role=FieldUI.Text(left.transform,"Role","",18,.05f,.77f,.95f,.95f,FieldUI.Cyan,true);
        objective=FieldUI.Text(left.transform,"Objective text","",23,.05f,.31f,.95f,.75f);
        stats=FieldUI.Text(left.transform,"Clock and score","",17,.05f,.13f,.95f,.30f,FieldUI.Muted,true);
        for(int i=0;i<7;i++)steps[i]=FieldUI.Panel(left.transform,"Step"+i,.05f+i*.13f,.06f,.17f+i*.13f,.085f,FieldUI.Muted).GetComponent<Image>();
        var net=FieldUI.Panel(root.transform,"Connection",.79f,.855f,.98f,.97f,new Color(.03f,.07f,.12f,.88f));FieldUI.Icon(net.transform,"connection",.04f,.55f,.17f,.93f);session=FieldUI.Text(net.transform,"Session","",19,.20f,.55f,.96f,.93f,FieldUI.White,true);connection=FieldUI.Text(net.transform,"Ping","",17,.06f,.08f,.84f,.50f,FieldUI.Green,true);quality=FieldUI.Panel(net.transform,"Quality",.90f,.16f,.95f,.42f,FieldUI.Green).GetComponent<Image>();
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("HUD_CONNECTION",net.GetComponent<RectTransform>());
        var mate=FieldUI.Panel(root.transform,"Teammate",.79f,.10f,.98f,.25f,new Color(.03f,.07f,.12f,.88f));FieldUI.Text(mate.transform,"Label","CANAL DE EQUIPO / 02",14,.06f,.76f,.95f,.94f,FieldUI.Cyan,true);team=FieldUI.Text(mate.transform,"Role","",21,.06f,.40f,.84f,.73f);activity=FieldUI.Text(mate.transform,"Activity","",16,.06f,.05f,.84f,.39f,FieldUI.Muted);voice=FieldUI.Icon(mate.transform,"mic",.86f,.30f,.97f,.70f,FieldUI.Muted);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("HUD_TEAMMATE_VOICE",mate.GetComponent<RectTransform>());
        FieldUI.Text(root.transform,"Shortcuts","TAB  Tablet    F2  Chat    F3  Equipo    ESC  Menú",17,.55f,.025f,.98f,.075f,FieldUI.White,true).alignment=TextAlignmentOptions.Right;
        cross=FieldUI.Panel(root.transform,"Reticle",.499f,.498f,.501f,.502f,FieldUI.White);cross.GetComponent<Image>().raycastTarget=false;
        prompt=FieldUI.Panel(root.transform,"Target prompt",.37f,.32f,.63f,.46f,new Color(.03f,.07f,.12f,.85f));FieldUI.Icon(prompt.transform,"server",.04f,.20f,.20f,.85f);action=FieldUI.Text(prompt.transform,"Action","",24,.24f,.15f,.97f,.90f);
        alert=FieldUI.Panel(root.transform,"Mission notification",.02f,.04f,.37f,.16f,new Color(.03f,.07f,.12f,.93f));FieldUI.Icon(alert.transform,"alert",.025f,.20f,.12f,.80f,FieldUI.Red);alertText=FieldUI.Text(alert.transform,"Message","",21,.15f,.10f,.96f,.90f);notification=alert.AddComponent<CanvasGroup>();notification.alpha=0;
        foreach(var g in root.GetComponentsInChildren<Graphic>())g.raycastTarget=false;
    }
    void Update()
    {
        if(root==null)return;var m=CooperativeIncident.Instance;var r=RoleManager.Instance;bool show=m!=null&&m.IsOnline&&r!=null&&!CyberDefense.UI.CyberFrontEnd.IsBlocking&&!CyberDefense.UI.HeatSessionUI.IsPaused&&!RoleTerminalUI.TabletVisible;
        root.SetActive(show);if(!show)return;
        if(subscribed!=m){if(subscribed!=null)subscribed.EventPresented-=Notify;subscribed=m;m.EventPresented+=Notify;until=Time.unscaledTime+5;alertText.text="Operación activa. Revisa el objetivo de tu rol.";}
        var me=r.LocalRole;var other=me==RoleType.Admin?m.Investigator:m.Administrator;
        role.text=(me==RoleType.Admin?"ADMINISTRADOR":"PENTESTER")+" / OPERACIÓN "+m.IncidentNumber.ToString("00");
        bool own=m.TryGetStep(out var step)&&step.authorizedRole==me;
        objective.text=m.Finished?(m.Phase==MissionPhase.Complete?"Operación verificada":"Operación interrumpida"):own?step.objective:me==RoleType.Admin?"Revisa los tickets y coordina la respuesta":"Espera la respuesta del Administrador";
        stats.text=TimeSpan.FromSeconds(m.Elapsed).ToString(@"mm\:ss")+"  /  "+m.NetScore+" PTS";
        for(int i=0;i<steps.Length;i++){steps[i].gameObject.SetActive(i<m.StepCount);steps[i].color=i<m.CurrentStep?FieldUI.Green:i==m.CurrentStep?FieldUI.Cyan:FieldUI.PanelColor;}
        session.text=FusionConnection.Instance?.CurrentRoomCode;bool online=m.Runner.IsConnectedToServer;double ping=m.Runner.GetPlayerRtt(m.Runner.LocalPlayer)*1000;
        connection.text=online?"EN LÍNEA  / "+Math.Round(ping)+" ms":"RECONECTANDO";quality.color=!online?FieldUI.Red:ping>180?FieldUI.Red:ping>90?new Color(1,.8f,.45f):FieldUI.Green;
        bool present=other!=PlayerRef.None&&m.Runner.ActivePlayers.Contains(other);team.text=(me==RoleType.Admin?"Pentester":"Administrador")+(present?" · En línea":" · Desconectado");
        activity.text=!present?"Esperando conexión":m.Finished?"Operación terminada":!own?(m.Operating?"Ejecutando una acción":"Trabajando en el objetivo"):"Esperando tu resultado";
        var avatar=present?m.Runner.GetPlayerObject(other):null;var speaker=avatar!=null?avatar.GetComponentInChildren<Speaker>():null;voice.color=speaker!=null&&speaker.IsPlaying?FieldUI.Green:FieldUI.Muted;
        bool target=MissionWorldPresentation.TryTarget(out _,out var label);prompt.SetActive(target);action.text=label;cross.SetActive(!ChatSystem.Instance||!ChatSystem.Instance.IsOpen);
        float wanted=Time.unscaledTime<until?1:0;notification.alpha=Mathf.MoveTowards(notification.alpha,wanted,Time.unscaledDeltaTime*5);alert.GetComponent<RectTransform>().anchoredPosition=new Vector2(-25*(1-notification.alpha),0);
        var legacy=GameObject.Find("GameCanvas");if(legacy!=null){var details=legacy.transform.Find("Room Details");if(details!=null)details.gameObject.SetActive(false);}
    }
    void Notify(MissionRecord record){alertText.text=record.Detail.ToString();until=Time.unscaledTime+5;notification.alpha=0;}
    void OnDestroy(){if(subscribed!=null)subscribed.EventPresented-=Notify;if(root!=null)Destroy(root);}
}
