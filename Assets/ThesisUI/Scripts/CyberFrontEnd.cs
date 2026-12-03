using System;
using System.Collections;
using System.Linq;
using AvocadoShark;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CyberDefense.UI
{
    // Native uGUI presentation. Session, voice and mission authority remain in Fusion.
    public partial class CyberFrontEnd : MonoBehaviour
    {
        public static CyberFrontEnd Instance {get;private set;}
        public static bool IsBlocking=>Instance!=null && Instance.inGame && Instance.GetComponent<Canvas>().enabled;
        public static readonly Color Cyan=Hex("38CDE8"), Amber=Hex("FFB547"), Muted=Hex("8CA1B5"), White=Hex("E4EDF5"), Navy=Hex("080F1B"), Green=Hex("35D399");
        const string MenuPath="Assets/Clean Multiplayer Pro/Scenes/Menu.unity";
        const string GamePath="Assets/Clean Multiplayer Pro/Scenes/Game.unity";
        const string EnvironmentPath="Assets/Clean Multiplayer Pro/Scenes/Environment 1.unity";
        Transform content; TMP_Text notice; TMP_Text[] navigation=new TMP_Text[6];
        int page=-1; bool inGame; Action refresh;
        Canvas legacyCanvas; bool legacyEnabled,legacySuppressed; int briefingIncident=-1; bool reviewingRoles;
        Coroutine screenAnimation;
        public int CurrentPage=>page;
        public static Color Hex(string code){ColorUtility.TryParseHtmlString("#"+code,out var c);return c;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install(){Instance=null;SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;}
        static void Loaded(Scene scene,LoadSceneMode mode)
        {
            if(scene.path!=MenuPath && scene.path!=GamePath)return;
            var prefab=Resources.Load<GameObject>("CyberFrontend");if(prefab==null)return;
            var go=Instantiate(prefab);SceneManager.MoveGameObjectToScene(go,scene);
            var ui=go.GetComponent<CyberFrontEnd>();ui.inGame=scene.path==GamePath;Instance=ui;
            ui.BindShell();ui.Show(ui.inGame?4:0);
            if(!ui.inGame)ui.StartCoroutine(ui.MenuBackdrop(scene));
        }
        public void BuildShell()
        {
            var canvas=GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=350;
            var scaler=GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1440,900);scaler.matchWidthOrHeight=.5f;
            var wash=Panel(transform,"Backdrop",new Vector2(0,0),Vector2.one,false);wash.GetComponent<Image>().color=new Color(.025f,.055f,.09f,.96f);
            Text(transform,"Brand","CYBER <color=#38CDE8>DEFENSE</color>",20,.05f,.91f,.5f,.97f,White);
            Text(transform,"Status","● SISTEMA ACTIVO",14,.68f,.91f,.95f,.97f,Green,TextAlignmentOptions.Right);
            Line(transform,.05f,.905f,.95f,.9065f);
            Rect("Content",transform,new Vector2(.12f,.17f),new Vector2(.88f,.87f));
            Line(transform,.05f,.12f,.95f,.1215f);
            Text(transform,"Footer","SIMULACIÓN COOPERATIVA · 2 OPERADORES",14,.05f,.073f,.8f,.115f,Muted);
            Text(transform,"Version","V.1.0",14,.85f,.073f,.95f,.115f,Muted,TextAlignmentOptions.Right);
            var nav=Panel(transform,"Navigation",Vector2.zero,new Vector2(1,.065f),false);nav.GetComponent<Image>().color=Hex("0C1622");
            string[] labels={"Bienvenida","Menú principal","Perfil","Salas","Roles","Briefing"};
            for(int i=0;i<6;i++)Text(nav.transform,"Step"+i,$"0{i+1}  {labels[i]}",13,.12f+i*.128f,.1f,.12f+(i+1)*.128f,.9f,Muted,TextAlignmentOptions.Center);
        }
        void BindShell(){content=transform.Find("Content");for(int i=0;i<6;i++)navigation[i]=transform.Find("Navigation/Step"+i).GetComponent<TMP_Text>();}
        public void Show(int next)
        {
            ClearPreview();
            page=next;refresh=null;notice=null;
            foreach(Transform child in content){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            for(int i=0;i<6;i++)navigation[i].color=i==page?Cyan:Muted;
            DrawPage(next);
            AnimateScreen();
        }
        void AnimateScreen()
        {
            if(screenAnimation!=null)StopCoroutine(screenAnimation);
            screenAnimation=StartCoroutine(RevealScreen());
        }
        IEnumerator RevealScreen()
        {
            var group=content.GetComponent<CanvasGroup>();if(group==null)group=content.gameObject.AddComponent<CanvasGroup>();
            var rect=(RectTransform)content;
            group.interactable=false;group.blocksRaycasts=true;
            float elapsed=0;
            while(elapsed<.24f)
            {
                elapsed+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(elapsed/.24f);float ease=1-Mathf.Pow(1-t,3);
                group.alpha=ease;rect.anchoredPosition=new Vector2(0,18*(1-ease));
                yield return null;
            }
            group.alpha=1;group.interactable=true;rect.anchoredPosition=Vector2.zero;screenAnimation=null;
        }
        partial void DrawPage(int next);
        void Update()
        {
            refresh?.Invoke();
            if(!inGame){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;return;}
            var m=CooperativeIncident.Instance;
            if(m!=null&&m.IsOnline)
            {
                if(briefingIncident!=m.IncidentNumber){briefingIncident=m.IncidentNumber;reviewingRoles=false;}
                if(m.Phase==MissionPhase.Tutorial&&page!=5&&!reviewingRoles)Show(5);
                if(m.Phase==MissionPhase.Waiting&&page!=4)Show(4);
            }
            bool show=m==null||!m.IsOnline||m.Phase==MissionPhase.Waiting||m.Phase==MissionPhase.Tutorial;
            GetComponent<Canvas>().enabled=show;
            UpdateLobbyCamera(show);
            if(show){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        }
        void LateUpdate()
        {
            if(!inGame)return;
            if(legacyCanvas==null){var go=GameObject.Find("GameCanvas");if(go!=null){legacyCanvas=go.GetComponent<Canvas>();legacyEnabled=legacyCanvas.enabled;}}
            if(legacyCanvas==null)return;
            if(IsBlocking){legacyCanvas.enabled=false;legacySuppressed=true;}
            else if(legacySuppressed){legacyCanvas.enabled=legacyEnabled;legacySuppressed=false;}
        }
        IEnumerator MenuBackdrop(Scene menu)
        {
            foreach(var root in menu.GetRootGameObjects())foreach(var canvas in root.GetComponentsInChildren<Canvas>(true))
                // Preserve the session report displayed above the front end on return.
                if(canvas!=GetComponent<Canvas>() && canvas.sortingOrder<900)canvas.enabled=false;
            if(!SceneManager.GetSceneByPath(EnvironmentPath).isLoaded)yield return SceneManager.LoadSceneAsync(EnvironmentPath,LoadSceneMode.Additive);
            var camera=Camera.main;var server=FindFirstObjectByType<ServidorRed>();
            if(camera!=null&&server!=null){var target=server.transform.position+Vector3.up*1.2f;camera.transform.position=target+new Vector3(5,1.3f,6);camera.transform.LookAt(target);camera.fieldOfView=55;}
        }
        void OnDestroy(){ClearPreview();if(legacyCanvas!=null&&legacySuppressed)legacyCanvas.enabled=legacyEnabled;if(Instance==this)Instance=null;}
        public static GameObject Rect(string name,Transform parent,Vector2 min,Vector2 max)
        {var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;return go;}
        public static GameObject Panel(Transform parent,string name,Vector2 min,Vector2 max,bool framed=true)
        {var go=Rect(name,parent,min,max);var image=go.AddComponent<Image>();image.sprite=Resources.Load<Sprite>("ReferenceUI/"+(framed?"panel":"fill"));image.type=Image.Type.Sliced;image.color=Color.white;return go;}
        public static TMP_Text Text(Transform parent,string name,string value,float size,float x,float y,float x2,float y2,Color color,TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft)
        {var t=UIFactory.CreateText(name,parent,value,size,new Vector2(x,y),new Vector2(x2,y2),alignment,color,null);t.raycastTarget=false;return t;}
        static void Line(Transform parent,float x,float y,float x2,float y2)
        {Panel(parent,"Divider",new Vector2(x,y),new Vector2(x2,y2),false).GetComponent<Image>().color=Hex("35556A");}
        Button Button(string name,string label,Transform parent,float x,float y,float x2,float y2,Action action,bool primary=false)
        {
            var go=Panel(parent,name,new Vector2(x,y),new Vector2(x2,y2));var image=go.GetComponent<Image>();image.sprite=Resources.Load<Sprite>("ReferenceUI/"+(primary?"primary":"button"));
            var b=go.AddComponent<Button>();b.targetGraphic=image;var colors=b.colors;colors.highlightedColor=new Color(.65f,1,1);colors.selectedColor=colors.highlightedColor;colors.disabledColor=new Color(.55f,.55f,.55f,.5f);b.colors=colors;
            go.AddComponent<CyberButtonFeedback>();
            var t=Text(go.transform,"Label",label,18,.05f,0,.95f,1,primary?Navy:White,primary?TextAlignmentOptions.Center:TextAlignmentOptions.MidlineLeft);if(primary)t.fontStyle=FontStyles.Bold;
            b.onClick.AddListener(()=>action());return b;
        }
        void Heading(string eyebrow,string title){var t=Text(content,"Eyebrow",eyebrow,14,0,.91f,1,.97f,Cyan);t.characterSpacing=4;Text(content,"Title",title,40,0,.79f,1,.91f,White);}
        void Welcome()
        {
            var icon=Panel(content,"Shield",new Vector2(.45f,.68f),new Vector2(.55f,.88f),false).GetComponent<Image>();icon.sprite=Resources.Load<Sprite>("ReferenceUI/shield");icon.preserveAspect=true;icon.color=Cyan;
            var t=Text(content,"Eyebrow","CENTRO DE OPERACIONES",14,0,.58f,1,.65f,Cyan,TextAlignmentOptions.Center);t.characterSpacing=4;
            Text(content,"Title","CYBER <color=#38CDE8>DEFENSE</color>",72,0,.40f,1,.57f,White,TextAlignmentOptions.Center);
            Text(content,"Tagline","Detecta. Coordina. Protege.",22,0,.29f,1,.39f,Muted,TextAlignmentOptions.Center);
            Button("Start","INICIAR SISTEMA  ›",content,.34f,.12f,.66f,.22f,()=>Show(1),true);
            if(!string.IsNullOrEmpty(FusionConnection.LastConnectionError))Text(content,"ConnectionError","No se pudo mantener la conexión. "+FusionConnection.LastConnectionError,16,0,.01f,1,.10f,Amber,TextAlignmentOptions.Center).richText=false;
        }
    }
}
