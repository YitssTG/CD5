using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using AvocadoShark;
using StarterAssets;

// Local tablet/PC view. No UI callback can mutate mission state directly.
public partial class RoleTerminalUI : MonoBehaviour
{
    [SerializeField] private RoleManager roleManager;
    [SerializeField] private IncidentUISkin skin;
    private static RoleTerminalUI instance;
    public static bool TabletVisible => instance != null && instance.visible;
    public static bool TabletInteractive => TabletVisible && instance.pointer;
    public static int TabletPage => instance != null ? instance.page : 0;
    public static bool IsOpen => instance != null && instance.visible && instance.pointer;
    public static string CurrentIdentifierText => instance != null && instance.identifier != null ? instance.identifier.text : string.Empty;
    public static int DraftDiagnosis => instance != null ? instance.diagnosis : -1;
    public static int DraftSeverity => instance != null ? instance.severity : -1;
    public static int DraftRecommendation => instance != null ? instance.recommendation : -1;
    public static int DraftSystem => instance != null ? instance.system : -1;
    public static int DraftEvidenceMask => instance != null ? instance.evidenceMask : 0;
    public static bool HasOverviewSelection => instance != null && instance.Mission != null && instance.Mission.TryGetStep(out var s) && s.HasMinigame && instance.selection.CanConfirm(s.minigame);
    public static bool DetailsShown => instance != null && instance.showDetails;
    public static bool IsTyping => EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null &&
        EventSystem.current.currentSelectedGameObject.TryGetComponent<TMP_InputField>(out var field) && field.isFocused;
    private GameObject panel, form, bodyViewport;
    private GameObject ipRoot;
    private GameObject traceRoot;
    private GameObject routingRoot;
    private GameObject circuitRoot;
    private SignalTraceView traceView;
    private NetworkRoutingView routingView;
    private CircuitRepairView circuitView;
    private IpTrackerView ipTrackerView;
    private PhishingMemoryView memoryView;
    private BruteForceView bruteView;
    private SqlDiagnosisView sqlView;
    private PhishingInspectionView mailView;
    private IncidentReportView reportView;
    private Button detailsButton;
    private bool showDetails, showReport;
    private GameObject hudPanel;
    private CanvasGroup gameCanvasGroup;
    private bool gameCanvasHidden;
    private float savedCanvasAlpha;
    private bool savedCanvasInteractable, savedCanvasRaycasts;
    private RectTransform panelRect;
    private Transform overlayRoot;
    private bool showForm, showIdentifier;
    private readonly System.Collections.Generic.HashSet<GameObject> visibleControls = new System.Collections.Generic.HashSet<GameObject>();
    private CanvasGroup group;
    private TMP_Text title, body, hud, toast, error, progressLabel;
    private TMP_Text controls;
    private Image progress;
    private TMP_InputField identifier, comment;
    private Button primary, secondary, hint;
    private Button[] options = new Button[4], fields = new Button[4], evidence = new Button[4];
    private Button[] tabs = new Button[4];
    private int displayedPage = -1;
    private MinigameSelection selection = new MinigameSelection();
    private int page, revision = -1, currentIncident = -1, step = -1, diagnosis = -1, severity = -1, recommendation = -1, system = -1, evidenceMask, verifyServiceChoice = -1;
    private bool visible, pointer, pc;
    private float blend, toastUntil;
    private int tutorialPage;
    private CooperativeIncident subscribed;
    private MissionPresentationConfig config;
    private IncidentUISkin currentSkin;
    private AudioSource sound;
    private AudioSource scannerSound;
    private float lastBeepAt = -1f;
    private float lastEventSfxAt = -1f;
    private Action primaryAction, secondaryAction;
    private string localNotice;
    private static readonly string[] evidenceLabels = { "Formulario usado como una orden", "La busqueda cambio", "Datos privados sin sesion", "Correo sospechoso (no observado)" };

    private void Start()
    {
        instance = this; config = MissionPresentationConfig.Load();
        currentSkin = skin != null ? skin : config.pentesterSkin != null ? config.pentesterSkin : IncidentUISkin.CreateDefault();
        Build();
        var sfxGroup = CyberDefense.UI.CyberAudioSettings.GetGroup(CyberDefense.UI.CyberAudioChannel.SFX);
        sound = gameObject.AddComponent<AudioSource>(); sound.playOnAwake = false; sound.spatialBlend = 0; sound.outputAudioMixerGroup = sfxGroup;
        scannerSound = gameObject.AddComponent<AudioSource>(); scannerSound.playOnAwake = false; scannerSound.spatialBlend = 0; scannerSound.loop = true; scannerSound.outputAudioMixerGroup = sfxGroup;
        BruteForceView.OnSfxCue += PlayMinigameSfx;
        PhishingMemoryView.OnSfxCue += PlayMinigameSfx;
        NetworkRoutingView.OnSfxCue += PlayMinigameSfx;
        CircuitRepairView.OnSfxCue += PlayMinigameSfx;
        gameObject.AddComponent<MissionWorldPresentation>();
    }
    private void PlayUiBeep(float volume = .22f, float pitch = 1f)
    {
        if (sound == null || config == null || Time.unscaledTime - lastBeepAt < .05f) return;
        AudioClip clip = config.touchBeep != null ? config.touchBeep : config.click;
        if (clip == null) return;
        lastBeepAt = Time.unscaledTime;
        sound.pitch = pitch;
        sound.PlayOneShot(clip, volume);
    }
    private void PlayMinigameSfx(string cue)
    {
        if (sound == null || config == null) return;
        if (cue == "select" || cue == "disconnect") { PlayUiBeep(cue == "disconnect" ? .18f : .20f, cue == "disconnect" ? .82f : 1f); return; }
        if (cue == "reset") { PlayUiBeep(.22f, .9f); return; }
        AudioClip clip = cue == "error"
            ? (config.alert != null ? config.alert : config.notification)
            : (cue == "hit" || cue == "win" || cue == "connect" || cue == "dest" ? (config.notification != null ? config.notification : config.click) : config.click);
        if (clip == null) return;
        sound.pitch = cue == "error" ? .95f : cue == "win" ? 1.22f : cue == "dest" ? 1.18f : cue == "hit" || cue == "connect" ? 1.12f : 1.15f;
        sound.PlayOneShot(clip, cue == "timer" ? .16f : cue == "error" ? .30f : cue == "win" ? .36f : .26f);
    }
    private RoleType MyRole => roleManager != null && roleManager.IsOnline ? roleManager.LocalRole : RoleType.SinAsignar;
    private CooperativeIncident Mission => CooperativeIncident.Instance;
    public static void OpenLocalTerminal()
    {
        if (instance == null || instance.Mission == null || !instance.Mission.IsOnline || IsTyping || CyberDefense.UI.HeatSessionUI.IsPaused) return;
        if (MissionWorldPresentation.TryTarget(out _,out _))
        { instance.pc = true; instance.page = instance.Mission.Phase == MissionPhase.Tutorial ? 3 : instance.MyRole == RoleType.Admin && !instance.Mission.ParallelSqlMode ? 1 : 0; instance.Open(true); }
    }
    public static bool ConsumeEscape()
    {
        if (IsTyping)
        {
            var selected = EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>();
            selected.DeactivateInputField(); EventSystem.current.SetSelectedGameObject(null); return true;
        }
        if (instance == null || !instance.visible) return false;
        instance.Open(false);
        CyberDefense.UI.HeatSessionUI.RefreshGameplayInput(); return true;
    }
    private void Open(bool value)
    {
        bool wasOpen = visible;
        if (wasOpen && !value && traceView != null) traceView.Leave();
        visible = value; pointer = value;
        if (!value) { pc = false; if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null); }
        if (wasOpen != value && sound != null && config != null)
        {
            localNotice = null;
            AudioClip clip = value
                ? (pc && config.serverOpen != null ? config.serverOpen : config.openTablet != null ? config.openTablet : config.click)
                : config.closeTablet;
            if (clip != null) { sound.pitch = 1f; sound.PlayOneShot(clip, value ? .38f : .32f); }
        }
        PublishTablet(); CyberDefense.UI.HeatSessionUI.RefreshGameplayInput();
    }
    private void PublishTablet()
    {
        if (FusionConnection.Instance != null && FusionConnection.Instance.TryGetLocalPlayerComponent(out PlayerRole p)) p.TabletRaised = visible;
    }
    private void OnDisable() { if (panel != null) Open(false); SetGameCanvasHidden(false); }
    private void OnDestroy()
    {
        SetGameCanvasHidden(false);
        BruteForceView.OnSfxCue -= PlayMinigameSfx;
        PhishingMemoryView.OnSfxCue -= PlayMinigameSfx;
        NetworkRoutingView.OnSfxCue -= PlayMinigameSfx;
        CircuitRepairView.OnSfxCue -= PlayMinigameSfx;
        if (subscribed != null) subscribed.EventPresented -= OnEvent;
        if (panel != null) Destroy(panel);
        if (instance == this) instance = null;
    }
    private void OnEvent(MissionRecord record)
    {
        toast.text = record.Detail.ToString(); toastUntil = Time.unscaledTime + 5;
        if (sound != null && config != null && Time.unscaledTime - lastEventSfxAt >= .15f)
        {
            AudioClip clip = record.Kind == MissionEventKind.Error && config.alert != null ? config.alert : config.notification;
            if (clip != null)
            {
                lastEventSfxAt = Time.unscaledTime;
                sound.pitch = 1f;
                sound.PlayOneShot(clip, record.Kind == MissionEventKind.Error ? .30f : .28f);
            }
        }
    }
    private void Update()
    {
        if (panel == null) return;
        if (CyberDefense.UI.CyberFrontEnd.IsBlocking) { Open(false); Animate(); return; }
        if (roleManager == null) roleManager = RoleManager.Instance;
        var m = Mission;
        if (m == null || !m.IsOnline || MyRole == RoleType.SinAsignar) { Open(false); hud.text = "Conectando con el equipo..."; Animate(); return; }
        if (subscribed != m)
        { if (subscribed != null) subscribed.EventPresented -= OnEvent; subscribed = m; subscribed.EventPresented += OnEvent; }
        if (currentIncident != m.IncidentNumber)
        { currentIncident = m.IncidentNumber; page = 0; tutorialPage = 0; evidenceMask = 0; diagnosis = severity = recommendation = system = -1; comment.text = ""; identifier.text = ""; localNotice = null; }
        if (step != m.CurrentStep) { step = m.CurrentStep; selection.Clear(); verifyServiceChoice = -1; }
        revision = m.Revision;
        bool paused = CyberDefense.UI.HeatSessionUI.IsPaused;
        if (!paused && !IsTyping && Keyboard.current != null)
        {
            if (Keyboard.current.tabKey.wasPressedThisFrame) { pc = false; if (!visible) { Open(true); } else Open(false); }
            if (visible && !pc && Keyboard.current.f1Key.wasPressedThisFrame) { pointer = !pointer; if (!pointer && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null); }
        }
        if (!paused && (!visible || !pointer) && !IsTyping && FusionConnection.Instance != null &&
            FusionConnection.Instance.TryGetLocalPlayerComponent(out StarterAssetsInputs input) && input.interact)
        { input.interact = false; OpenLocalTerminal(); }
        if (pc && !m.IsNear(m.Runner.LocalPlayer, MyRole, out _)) { Open(false); localNotice = "Te alejaste de la estacion."; }
        if (m.Finished && !visible) { pc = false; page = 2; Open(true); }
        bool scanning = m.Phase == MissionPhase.Active && m.Operating && m.Runner != null && m.Operator == m.Runner.LocalPlayer;
        if (scannerSound != null && config != null && config.scannerLoop != null)
        {
            if (scanning && !scannerSound.isPlaying) { scannerSound.clip = config.scannerLoop; scannerSound.volume = .22f; scannerSound.Play(); }
            else if (!scanning && scannerSound.isPlaying) scannerSound.Stop();
        }
        TrackCompletion(m);
        PublishTablet(); Animate();
        var nextSkin = MyRole == RoleType.Admin ? config.adminSkin : config.pentesterSkin;
        if (nextSkin != null && nextSkin != currentSkin)
        {
            currentSkin = nextSkin; panel.GetComponent<Image>().color = currentSkin.panelBackground;
            title.color = progress.color = currentSkin.titleColor;
        }
        string objective = m.IsPhishing && m.Phase == MissionPhase.Active && MyRole == RoleType.Admin && m.RoutingAvailable ? (m.CurrentStep < 2 ? "Completa las 3 fases de Network Routing." : "Completa Network Routing y contiene el riesgo.") : m.IsPhishing && m.Phase == MissionPhase.Active && MyRole == RoleType.Admin && m.CircuitAvailable ? (m.CurrentStep < 2 ? "Restaura el circuito 5x5 en Circuit Repair." : "Completa Circuit Repair y contiene el riesgo.") : m.IsPhishing && m.CurrentStep == 1 && !m.TraceNodeLocated ? (MyRole == RoleType.Pentester ? "Rastrea el enlace malicioso en Signal Trace." : "Prepara la revisión del reporte del Pentester.") : m.ParallelSqlMode ? ParallelObjective(m, MyRole) : m.TryGetStep(out var active) ? active.objective : "Mision resuelta";
        string clock = TimeSpan.FromSeconds(m.Elapsed).ToString(@"mm\:ss");
        m.IsNear(m.Runner.LocalPlayer, MyRole, out float distance);
        string location = float.IsInfinity(distance) ? "Estacion no disponible" : $"{(MyRole == RoleType.Pentester ? m.Definition.serverId : "PC ADMIN")} a {distance:0.0} m";
        hud.text = $"{(MyRole == RoleType.Admin ? "ADMINISTRADOR" : "PENTESTER")}  ·  {clock}  ·  {m.NetScore} pts\n" +
            (m.Phase == MissionPhase.Tutorial ? "Explora. Abre la tablet para comenzar." : objective);
        int unread = ChatSystem.Instance != null ? ChatSystem.Instance.Unread : 0;
        controls.text = "TAB Tablet   ·   F2 Chat" + (unread > 0 ? $" ({unread})" : "") + "   ·   F3 Equipo   ·   ESC Menu" +
            (distance <= m.Definition.interactionRadius ? "\nE · Interactuar con tu estacion" : "");
        if (FusionConnection.Instance != null && FusionConnection.Instance.TryGetLocalPlayerComponent(out StarterAssetsInputs voiceInput) && voiceInput.pushToTalk) hud.text += "   |   MIC ACTIVO";
        toast.gameObject.SetActive(false);
        if (visible) Refresh();
        if (m.Phase != MissionPhase.Waiting) MissionExitReport.Capture(m);
    }
    private void Animate()
    {
        Canvas tablet = TabletPresentation.LocalScreen;
        Transform destination = tablet != null ? tablet.transform : overlayRoot;
        if (panelRect.parent != destination)
        {
            panelRect.SetParent(destination, false);
            panelRect.localRotation = Quaternion.identity; panelRect.localScale = Vector3.one;
        }
        blend = Mathf.MoveTowards(blend, visible ? 1 : 0, Time.unscaledDeltaTime / Mathf.Max(.1f, config.transitionSeconds));
        SetGameCanvasHidden(false); // Chat and team panels retain their existing shortcuts.
        if (hudPanel != null) hudPanel.SetActive(false);
        if (controls != null) controls.gameObject.SetActive(false);
        if (toast != null && visible) toast.gameObject.SetActive(false);
        panel.SetActive(tablet != null && blend > .001f); group.alpha = blend * Mathf.Clamp01((Time.unscaledTime-tabChangedAt)/.16f);
        group.interactable = group.blocksRaycasts = visible && pointer && !CyberDefense.UI.HeatSessionUI.IsPaused;
        if (tablet != null)
        {
            tablet.worldCamera = Camera.main;
            panelRect.anchorMin = Vector2.zero; panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;
            return;
        }
        Vector2 min = pointer || pc ? new Vector2(.13f,.12f) : new Vector2(.50f,.03f);
        Vector2 max = pointer || pc ? new Vector2(.87f,.88f) : new Vector2(.98f,.59f);
        float smooth = 1-Mathf.Exp(-14*Time.unscaledDeltaTime);
        panelRect.anchorMin = Vector2.Lerp(panelRect.anchorMin, min + Vector2.down*(1-blend), smooth);
        panelRect.anchorMax = Vector2.Lerp(panelRect.anchorMax, max + Vector2.down*(1-blend), smooth);
        panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;
    }
    private void Refresh()
    {
        var m = Mission;
        if(displayedPage!=page)showDetails=false;
        title.text = (pc ? "ESTACION / " : "TABLET / ") + (MyRole == RoleType.Admin ? "ADMINISTRACION" : "INVESTIGACION") + $"  •  {(m.IsPhishing ? "PHISHING" : m.Definition.incidentId)}";
        showForm = showIdentifier = false;
        showReport = false;
        for(int i=0;i<options.Length;i++) {
            var r=(RectTransform)options[i].transform;
            r.anchorMin=new Vector2(.65f,.71f-i*.11f);r.anchorMax=new Vector2(.96f,.805f-i*.11f);
        }
        bool routingVisible = page == 0 && m.RoutingAvailable && MyRole == RoleType.Admin;
        bool circuitVisible = !routingVisible && page == 0 && m.CircuitAvailable && MyRole == RoleType.Admin;
        // IP Tracker is local presentation inside the existing tablet; authority remains CooperativeIncident.
        bool ipVisible = !routingVisible && !circuitVisible && page == 0 && ipTrackerView != null && ipTrackerView.ShouldShow(m, MyRole);
        bool hideBaseControls = ipVisible || routingVisible || circuitVisible;
        if (routingRoot != null) routingRoot.SetActive(routingVisible);
        if (routingVisible && routingView != null) routingView.Refresh(m, MyRole);
        if (circuitRoot != null) circuitRoot.SetActive(circuitVisible);
        if (circuitVisible && circuitView != null) circuitView.Refresh(m, MyRole);
        if (ipRoot != null) ipRoot.SetActive(ipVisible);
        if (ipVisible)
        {
            ipTrackerView.Refresh(m, MyRole);
            if (body != null) body.text = m.IpStatusText();
        }
        visibleControls.Clear();
        primaryAction = secondaryAction = null;
        float remaining = m.RetryAfter.RemainingTime(m.Runner) ?? 0;
        error.text = localNotice ?? m.LocalError ?? "";
        if (remaining > 0) error.text += $"\nReintento en {Mathf.CeilToInt(remaining)} s.";
        progress.transform.parent.gameObject.SetActive(m.Operating);
        progress.rectTransform.anchorMax = new Vector2(m.Progress,1);
        progressLabel.text = m.Operating ? $"Operacion simulada {m.Progress:P0} • permanece junto a tu estacion" : "";
        if (page == 3 && !m.Finished) Tutorial(m);
        else if (page == 2 || m.Finished) History(m);
        else if (page == 1) Tickets(m);
        else Overview(m);
        // Apply visibility once. Disabling and re-enabling a TMP input every frame
        // deactivates editing and clears EventSystem focus on every keystroke.
        SetVisible(form, showForm && !hideBaseControls); SetVisible(bodyViewport, !showForm && !hideBaseControls);
        SetVisible(identifier.gameObject, showIdentifier && !hideBaseControls);
        bool adminParallelVerification = m.ParallelSqlMode && MyRole == RoleType.Admin && m.CurrentStep == 6;
        bool canAct = adminParallelVerification || (!m.Operating && remaining <= 0);
        if (m.Phase == MissionPhase.Active) { primary.interactable &= canAct; secondary.interactable &= canAct; }
        if (m.Phase == MissionPhase.Active && !m.IsMemoryStep && !m.IsBruteForceStep && m.TryGetStep(out var stepData) && stepData.authorizedRole == MyRole && stepData.hints != null && stepData.hints.Length > 0)
        { visibleControls.Add(hint.gameObject); hint.interactable = canAct; Label(hint, $"Pista (-{m.HintCost} pts)");
            for(int i=0;i<stepData.hints.Length && i<30;i++) if(m.IsHintRevealed(i))
            { if(form.activeSelf) error.text += "\nPISTA: " + stepData.hints[i]; else body.text += "\nPISTA: " + stepData.hints[i]; } }
        foreach (var b in options) SetVisible(b.gameObject, visibleControls.Contains(b.gameObject) && !hideBaseControls);
        foreach (var b in new[] { primary, secondary, hint }) SetVisible(b.gameObject, visibleControls.Contains(b.gameObject) && !hideBaseControls);
        SetVisible(detailsButton.gameObject,visibleControls.Contains(detailsButton.gameObject) && !hideBaseControls);
        bool hasOptions = false;
        foreach (var b in options) hasOptions |= b.gameObject.activeSelf;
        var viewport = bodyViewport.GetComponent<RectTransform>();
        viewport.anchorMax = new Vector2(hasOptions && page!=2 && !m.Finished ? .62f : .96f, .83f);
        if (displayedPage != page)
        {
            tabChangedAt=Time.unscaledTime;
            bodyViewport.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;
            displayedPage = page;
        }
        bool memoryVisible = !hideBaseControls && page == 0 && m.Phase == MissionPhase.Active && m.IsMemoryStep && (MyRole == RoleType.Admin || !m.ParallelSqlMode);
        memoryView.gameObject.SetActive(memoryVisible);
        if (memoryVisible) memoryView.Refresh(m, MyRole);
        bool bruteVisible = !hideBaseControls && page == 0 && m.Phase == MissionPhase.Active && m.IsBruteForceStep && (m.IsPhishing || m.ServerIdentified || MyRole != RoleType.Pentester) && (MyRole == RoleType.Pentester || !m.ParallelSqlMode);
        bruteView.gameObject.SetActive(bruteVisible);
        if (bruteVisible) bruteView.Refresh(m, MyRole);
        bool sqlVisible=!hideBaseControls && page==0 && m.Phase==MissionPhase.Active && !m.IsPhishing && (m.CurrentStep==1 || m.CurrentStep==2) && (MyRole==RoleType.Pentester || !m.ParallelSqlMode);
        sqlView.gameObject.SetActive(sqlVisible);
        if(sqlVisible) { sqlView.Refresh(m,MyRole); hint.gameObject.SetActive(false); }
        bool traceVisible = !hideBaseControls && page == 0 && m.TraceAvailable && MyRole == RoleType.Pentester;
        if (traceRoot != null) traceRoot.SetActive(traceVisible);
        if (traceVisible) { traceView.Refresh(m, MyRole); SetVisible(bodyViewport, false); }
        bool mailVisible=!hideBaseControls && !traceVisible && page==0&&m.Phase==MissionPhase.Active&&m.IsPhishing&&(m.CurrentStep==0 || (m.CurrentStep==1 && m.TraceNodeLocated && MyRole==RoleType.Pentester));
        mailView.gameObject.SetActive(mailVisible);
        if(mailVisible){mailView.Refresh(m,MyRole);hint.gameObject.SetActive(false);}
        reportView.gameObject.SetActive(!hideBaseControls && showReport&&!showDetails);
        if(showReport && !hideBaseControls) {
            SetVisible(bodyViewport,showDetails);
            if(!showDetails)reportView.Refresh(m,page==1);
        }
        ApplyDesign(m,sqlVisible || memoryVisible || bruteVisible,mailVisible,ipVisible,traceVisible,routingVisible || circuitVisible);
    }
    private void Tutorial(CooperativeIncident m)
    {
        Details();
        string[] pages = m.IsPhishing ? new[] {
            "SEGUNDO INCIDENTE: PHISHING\nEste ejercicio es simulado. No abras enlaces reales ni introduzcas contrasenas.",
            "PENTESTER / ATACANTE AUTORIZADO\nAnaliza remitente, urgencia y dominio. Comunica al defensor un diagnostico basado en lo observado.",
            "DEFENSOR\nContiene el riesgo, revoca sesiones y recupera el acceso por un canal confiable. El pentester comprueba la respuesta." }
            : MyRole == RoleType.Pentester ? new[] {
            "EXPLORACION LIBRE\nWASD: caminar. Raton: mirar. Espacio: saltar. Shift: correr sin tablet.\nTAB saca/guarda tablet. Con ella puedes caminar mas despacio. F1 activa/desactiva el cursor. Al escribir se bloquea movimiento. ESC vuelve un nivel.",
            "INVESTIGACION\nBusca la etiqueta SRV-01. Introduce ese ID en la tablet cerca del servidor y analiza. E abre la estacion. Selecciona las evidencias de la consulta y el acceso anomalo.",
            "COOPERACION\nRedacta el ticket en tu tablet: servicio, diagnostico, evidencias, gravedad y recomendacion. El Administrador lo revisa. Puedes corregirlo si lo devuelve. Tu verificas la reparacion final. No puedes reparar." }
            : new[] {
            "EXPLORACION LIBRE\nWASD y raton para explorar. TAB tablet, F1 cursor y ESC volver. E abre tu PC al acercarte. El chat y la voz siguen disponibles. El incidente aun no consume tiempo de mision.",
            "REVISION\nTu tablet recibe un resumen del ticket. Introduce su codigo en la PC ADMIN para abrir el informe completo. Contrasta las evidencias; acepta o solicita una correccion.",
            "RESPUESTA\nCon reporte aceptado, identifica el servicio, contienelo y ordena la reparacion. El Pentester debe verificar antes de restaurar. Las decisiones incorrectas restan puntos. El reloj no se pausa al abrir interfaces." };
        body.text = $"TUTORIAL {tutorialPage+1}/{pages.Length}\n\n{pages[tutorialPage]}\n\n" +
            $"Preparados: Pentester {(m.PentesterReady ? "SI" : "NO")} / Administrador {(m.AdminReady ? "SI" : "NO")}";
        if (m.Phase != MissionPhase.Tutorial)
        {
            body.text += "\nEl tutorial esta disponible como referencia.";
            Secondary("Repetir tutorial guiado", () => { if (CyberDefense.Tutorial.TutorialDirector.Instance != null) CyberDefense.Tutorial.TutorialDirector.Instance.ReplayForCurrentRole(); });
            return;
        }
        bool ready = MyRole == RoleType.Pentester ? m.PentesterReady : m.AdminReady;
        if (ready) { body.text += "\nEsperando confirmacion del companero. Puedes guardar la tablet y explorar."; return; }
        if (tutorialPage < 2) Primary("Siguiente", () => tutorialPage++);
        else Primary("Tutorial completado: estoy preparado", () => m.ConfirmTutorial(false));
        Secondary("Omitir tutorial y confirmar preparado", () => m.ConfirmTutorial(true));
    }
    private void Overview(CooperativeIncident m)
    {
        Details();
        if (m.Phase == MissionPhase.Tutorial) { body.text = "Explora antes de iniciar. Abre la pestana TUTORIAL y confirma preparado cuando termines."; return; }
        if (!m.TryGetStep(out var stepData)) { body.text = "Esperando al equipo..."; return; }
        if (m.ParallelSqlMode && MyRole == RoleType.Admin && m.CurrentStep == 6)
        {
            body.text = "VERIFICACION DEL SERVICIO\nComprueba en tu PC que el portal de matriculas vuelve a estar accesible para el usuario legitimo. El Pentester comprueba la seguridad de la respuesta.\n\n" +
                (m.AdminVerifiedSql ? "Tu comprobacion esta registrada. " + (m.PentesterVerifiedSql ? "Ambas verificaciones completas." : "Esperando la prueba del Pentester.") : "El rastreo preliminar y el reporte aceptado ya respaldan esta comprobacion.");
            if (!m.AdminVerifiedSql)
            {
                for (int i = 0; i < 2; i++)
                {
                    int selected = i; var option = options[i]; visibleControls.Add(option.gameObject);
                    Label(option, (verifyServiceChoice == i ? "[X] " : "[ ] ") + (i == 0 ? "Portal de matriculas" : "Correo institucional"));
                    option.onClick.RemoveAllListeners(); option.onClick.AddListener(() => verifyServiceChoice = selected);
                }
                Primary("Confirmar acceso legitimo", () => m.VerifySqlService(verifyServiceChoice), verifyServiceChoice >= 0);
                if (!m.IsNear(m.Runner.LocalPlayer, MyRole, out _)) primary.interactable = false;
            }
            return;
        }
        if (m.ParallelSqlMode && MyRole == RoleType.Pentester && m.CurrentStep == 6 && m.PentesterVerifiedSql)
        { body.text = "Tu verificacion tecnica esta registrada. Esperando la comprobacion de acceso del Administrador."; return; }
        if (m.ParallelSqlMode && MyRole == RoleType.Admin && m.CurrentStep < 3 && m.IpAccessOpen)
        { body.text = "RASTREO PRELIMINAR COMPLETO\nYa localizaste el servidor. Prepara la intervencion y contrasta el servicio con el reporte cuando llegue. Contener requiere un ticket aceptado."; return; }
        if (m.ParallelSqlMode && MyRole == RoleType.Pentester && m.CurrentStep >= 3 && m.CurrentStep < 6)
        { body.text = "Tu reporte esta en manos del Administrador. Consulta TICKETS para ver si necesita correcciones y prepara la verificacion tecnica posterior a la recuperacion."; Primary("Abrir tickets", () => page = 1); return; }
        if (m.IsMemoryStep || (m.IsBruteForceStep && (m.IsPhishing || m.ServerIdentified || MyRole != RoleType.Pentester))) { body.text = ""; return; }
        if (m.IsPhishing && m.CurrentStep<=1) {body.text="";return;}
        if (!m.IsPhishing && (m.CurrentStep==1 || m.CurrentStep==2) && (MyRole==RoleType.Pentester || !m.ParallelSqlMode)) { body.text="";return; }
        bool authorized = MyRole == stepData.authorizedRole;
        body.text = $"PASO {m.CurrentStep+1}/{m.StepCount}\n{stepData.objective}\n\n";
        if (!authorized) { body.text += $"Tu companero ({stepData.authorizedRole}) esta trabajando en este paso.\nPuedes consultar tu tablet y comunicarte por chat/voz."; if (m.IpGateActive) body.text += "\n\n" + m.IpStatusText(); return; }
        if (!m.IsPhishing && (m.CurrentStep == 2 || m.CurrentStep == 3)) { body.text += "Continua desde la pestana TICKETS."; Primary("Abrir tickets", () => page = 1); return; }
        if (!m.IsPhishing && MyRole == RoleType.Pentester && !m.ServerIdentified)
        {
            body.text += "Introduce el ID que aparece en la etiqueta del servidor. La identificacion y el analisis requieren proximidad.\nNo hay penalizacion por escribir mal el ID.";
            showIdentifier = true; Placeholder(identifier, "ID del servidor, por ejemplo SRV-01");
            Primary("Conectar al servidor", () => m.Identify(identifier.text)); return;
        }
        body.text += stepData.briefing;
        if (stepData.HasMinigame)
        {
            body.text += "\n\n" + stepData.minigame.prompt;
            for (int i = 0; i < options.Length && i < stepData.minigame.options.Length; i++)
            {
                int index = i; var def = stepData.minigame; var b = options[i]; visibleControls.Add(b.gameObject);
                string prefix = def.IsSequence && selection.SequencePosition(i)>0 ? selection.SequencePosition(i)+". " : selection.IsPicked(i) ? "[X] " : "[ ] ";
                Label(b, prefix + def.options[i].label); b.onClick.RemoveAllListeners(); b.onClick.AddListener(() => selection.Pick(def,index));
            }
            Primary("Confirmar decision", () => m.Submit(selection.ChoiceValue(stepData.minigame), selection.MaskValue(stepData.minigame)), selection.CanConfirm(stepData.minigame));
        }
        else Primary("Iniciar analisis", () => m.Submit(-1));
        if (!m.IsPhishing && MyRole==RoleType.Admin && m.CurrentStep==4) Label(primary,"Pausar el servicio elegido");
        if (!m.IsNear(m.Runner.LocalPlayer, MyRole, out _)) { primary.interactable = false; body.text += "\n\nAcercate a tu estacion para ejecutar esta accion."; }
    }
    private void Tickets(CooperativeIncident m)
    {
        if (m.IsPhishing) { body.text="";Primary(m.CurrentStep<2?"Abrir diagnóstico":"Ver respuesta",()=>page=0);return; }
        if (m.Phase != MissionPhase.Active) { body.text = "Los tickets se habilitan durante el incidente."; return; }
        if (MyRole == RoleType.Pentester && m.CurrentStep == 2)
        {
            showForm = true;
            Label(fields[0], "DIAGNÓSTICO\n" + (diagnosis < 0 ? "elige una opcion" : TicketRules.DiagnosisName(diagnosis)));
            Label(fields[1], "PRIORIDAD\n" + (severity < 0 ? "elige una opcion" : TicketRules.SeverityName(severity)));
            Label(fields[2], "RECOMENDACIÓN\n" + (recommendation < 0 ? "elige una opcion" : TicketRules.RecommendationName(recommendation)));
            Label(fields[3], "SERVICIO\n" + (system < 0 ? "elige una opcion" : system == 0 ? "Portal de matriculas" : "Correo"));
            for(int i=0;i<4;i++) Label(evidence[i], ((evidenceMask & 1<<i)!=0 ? "[X] " : "[ ] ")+evidenceLabels[i]);
            RefreshDraftSelection();
            Primary("ENVIAR AL ADMIN", () => m.SendTicket(diagnosis,evidenceMask,severity,recommendation,system,comment.text), TicketRules.IsValid(diagnosis,evidenceMask,severity,recommendation,system));
            if(m.TicketState == TicketStatus.Returned) error.text = "Ticket devuelto: corrige sus campos y vuelve a enviarlo.";
            return;
        }
        if (m.Ticket.Version == 0) { body.text = "No hay tickets enviados. El Pentester debe analizar las evidencias y redactar el reporte."; return; }
        var t = m.Ticket; string code = TicketRules.Code(m.IncidentNumber,t.Version);
        body.text = $"TICKET {code}\nServidor: {m.Definition.serverId}\nGravedad indicada: {TicketRules.SeverityName(t.Severity)}\nEstado: {TicketStateName(m.TicketState)}\n";
        if (MyRole == RoleType.Admin && m.TicketState == TicketStatus.Returned)
        {
            body.text += "\nReporte devuelto. Espera el ticket corregido del Pentester y solicita su nuevo codigo.";
            return;
        }
        if (MyRole == RoleType.Admin && m.TicketUnlockedVersion != t.Version)
        {
            showIdentifier = true; Placeholder(identifier, "Codigo del ticket");
            Primary("Abrir reporte completo", () => m.UnlockTicket(identifier.text)); return;
        }
        showReport=true; Details();
        body.text += $"\nDiagnostico: {TicketRules.DiagnosisName(t.Diagnosis)}\nServicio: {(t.System==0 ? "Portal de matriculas" : "Correo")}\n" +
            $"Sugerencia: {TicketRules.RecommendationName(t.Recommendation)}\nComentario: {t.Comment}\n\nEvidencias marcadas:\n";
        for(int i=0;i<4;i++) if((t.EvidenceMask & 1<<i)!=0) body.text += "• " + evidenceLabels[i]+"\n";
        body.text += "\nREGISTROS ADJUNTOS\n" + m.Definition.evidence;
        if(MyRole == RoleType.Admin && m.CurrentStep==3 && m.TicketState==TicketStatus.Submitted)
        { Primary("ACEPTAR TICKET", () => m.ReviewTicket(true)); Secondary("RECHAZAR", () => m.ReviewTicket(false)); }
        else if(MyRole == RoleType.Admin && m.TicketState==TicketStatus.Accepted) Primary("Abrir operaciones",()=>page=0);
    }
    private void RefreshDraftSelection()
    {
        int[] choices = { diagnosis, severity, recommendation, system };
        for (int i = 0; i < fields.Length; i++)
        {
            var colors = fields[i].colors;
            colors.normalColor = choices[i] >= 0 ? MinimalTechUI.Border : MinimalTechUI.Background;
            colors.selectedColor = colors.normalColor;
            fields[i].colors = colors;
            fields[i].GetComponentInChildren<TMP_Text>().color = choices[i] >= 0 ? MinimalTechUI.Text : MinimalTechUI.Secondary;
            var evidenceColors = evidence[i].colors;
            evidenceColors.normalColor = (evidenceMask & (1 << i)) != 0 ? MinimalTechUI.Border : MinimalTechUI.Background;
            evidenceColors.selectedColor = evidenceColors.normalColor;
            evidence[i].colors = evidenceColors;
        }
    }

    private void History(CooperativeIncident m)
    {
        showReport=false; Details();
        body.text = showDetails ? m.TechnicalSummary()+"\n\nCRONOLOGIA\n"+m.Journal() : CompactTimeline(m);
        if (m.Finished)
        {
            Primary("Volver al menu", () => { MissionExitReport.Dismiss(); FusionConnection.Instance.ReturnToMenu(); });
            if (m.Phase == MissionPhase.Complete && m.TeamReady)
            {
                Secondary("Repetir (ambos deben confirmar)", () => m.RequestReplay(false));
                visibleControls.Add(options[0].gameObject); Label(options[0], "Intercambiar roles y repetir"); options[0].onClick.RemoveAllListeners(); options[0].onClick.AddListener(()=>m.RequestReplay(true));
                if (!m.IsPhishing) { visibleControls.Add(options[1].gameObject); Label(options[1], "Continuar a phishing (ambos)"); options[1].onClick.RemoveAllListeners(); options[1].onClick.AddListener(()=>m.RequestPhishing()); }
                for(int i=0;i<2;i++) { var r=(RectTransform)options[i].transform;r.anchorMin=new Vector2(.04f,.17f-i*.10f);r.anchorMax=new Vector2(.61f,.245f-i*.10f); }
                body.text += $"\nVotos: Admin {m.AdminReplay} / Pentester {m.PentesterReplay} (1 repetir, 2 intercambiar).";
            }
        }
    }
    private static string CompactTimeline(CooperativeIncident mission)
    {
        var text = new System.Text.StringBuilder();
        text.AppendLine("HISTORIAL · " + PhaseName(mission.Phase));
        for (int i = Mathf.Max(0, mission.RecordCount - mission.Records.Length); i < mission.RecordCount; i++)
        {
            var record = mission.Records[i % mission.Records.Length];
            string icon = record.Points < 0 ? "[!]" : record.Points > 0 ? "[+]" : "[·]";
            string message = record.Detail.ToString();
            if (message.Length > 100) message = message.Substring(0, 97) + "...";
            text.AppendLine($"{icon} {System.TimeSpan.FromSeconds(record.Seconds):mm\\:ss} · {record.Role} · {message}");
        }
        if (mission.RecordCount == 0) text.AppendLine("Esperando el primer evento.");
        return text.ToString();
    }

    private void Details() { visibleControls.Add(detailsButton.gameObject); Label(detailsButton,showDetails?"Ocultar detalles":"Ver detalles"); }
    private void Primary(string label, Action action, bool enabled=true) { visibleControls.Add(primary.gameObject); Label(primary,label); primary.interactable=enabled; primaryAction=action; }
    private void Secondary(string label, Action action) { visibleControls.Add(secondary.gameObject); Label(secondary,label); secondary.interactable=true; secondaryAction=action; }
    private static void Label(Button b,string text) { b.GetComponentInChildren<TMP_Text>().text=text; }
    private static string PhaseName(MissionPhase p) => p == MissionPhase.Active ? "MISION ACTIVA" : p == MissionPhase.Complete ? "RESUELTO" : p == MissionPhase.Interrupted ? "INTERRUMPIDA" : p == MissionPhase.Tutorial ? "TUTORIAL" : "ESPERANDO";
    private static string TicketStateName(TicketStatus s) => s == TicketStatus.Submitted ? "En revision" : s == TicketStatus.Returned ? "Devuelto" : s == TicketStatus.Accepted ? "Aceptado" : "Sin ticket";
    private static void Placeholder(TMP_InputField field,string text) { ((TMP_Text)field.placeholder).text=text; }
    private static void SetVisible(GameObject target, bool value) { if (target.activeSelf != value) target.SetActive(value); }
    private void SetGameCanvasHidden(bool hidden)
    {
        if (gameCanvasGroup == null && hidden)
        {
            var legacy = GameObject.Find("GameCanvas");
            if (legacy == null) return;
            gameCanvasGroup = legacy.GetComponent<CanvasGroup>();
            if (gameCanvasGroup == null) gameCanvasGroup = legacy.AddComponent<CanvasGroup>();
        }
        if (gameCanvasGroup == null || hidden == gameCanvasHidden) return;
        if (hidden)
        {
            savedCanvasAlpha = gameCanvasGroup.alpha; savedCanvasInteractable = gameCanvasGroup.interactable; savedCanvasRaycasts = gameCanvasGroup.blocksRaycasts;
            gameCanvasGroup.alpha = 0; gameCanvasGroup.interactable = false; gameCanvasGroup.blocksRaycasts = false;
        }
        else
        {
            gameCanvasGroup.alpha = savedCanvasAlpha; gameCanvasGroup.interactable = savedCanvasInteractable; gameCanvasGroup.blocksRaycasts = savedCanvasRaycasts;
        }
        gameCanvasHidden = hidden;
    }
    public static void ReleaseTabletScreen()
    {
        if (instance != null && instance.panelRect != null && instance.overlayRoot != null)
            instance.panelRect.SetParent(instance.overlayRoot, false);
    }
    private Button Button(Transform parent,string label,float x,float y,float w,float h,Action action)
    { var b=UIFactory.CreateButton(label,parent,label,new Vector2(x,y),new Vector2(x+w,y+h),currentSkin.buttonPrimary,currentSkin); b.onClick.AddListener(()=>{localNotice=null; action(); PlayUiBeep(.20f, 1f);}); return b; }
    private TMP_Text Text(Transform parent,string text,float x,float y,float w,float h,float size=22)
    { var t=UIFactory.CreateText("Text",parent,text,size,new Vector2(x,y),new Vector2(x+w,y+h),TextAlignmentOptions.TopLeft,currentSkin.bodyColor,currentSkin); t.richText=false;t.raycastTarget=false;t.font=MinimalTechUI.Font;t.margin=new Vector4(5f,3f,5f,3f);return t; }
    private TMP_InputField Input(Transform parent,float x,float y,float w,float h,string placeholder,int limit)
    {
        var go=UIFactory.CreatePanel("Input",parent,new Vector2(x,y),new Vector2(x+w,y+h),new Color(.07f,.12f,.16f),0,currentSkin);
        var field=go.AddComponent<TMP_InputField>(); var text=Text(go.transform,"",.025f,.07f,.95f,.86f,20); var ph=Text(go.transform,placeholder,.025f,.07f,.95f,.86f,20);
        ph.color=new Color(.55f,.65f,.7f); field.textViewport=go.GetComponent<RectTransform>();field.textComponent=(TextMeshProUGUI)text;field.placeholder=ph;field.characterLimit=limit;
        field.targetGraphic=go.GetComponent<Image>(); field.readOnly=false;
        field.caretColor=Color.white; field.customCaretColor=true; field.caretWidth=2;
        field.onSelect.AddListener(_=>CyberDefense.UI.HeatSessionUI.RefreshGameplayInput());
        field.onDeselect.AddListener(_=>CyberDefense.UI.HeatSessionUI.RefreshGameplayInput());return field;
    }
    private CanvasGroup completionGroup;
    private TMP_Text completionText;
    private string pendingCompletion;
    private float completionUntil;
    private int completionIncident = -1, completionStep;
    private bool completionIp, completionTrace, completionRouting, completionCircuit;

    private void BuildCompletionBanner()
    {
        var banner = UIFactory.CreatePanel("Minigame completion", panel.transform,
            new Vector2(.08f, .94f), new Vector2(.72f, .995f),
            new Color(.03f, .18f, .15f, .96f), 0, currentSkin);
        var image = banner.GetComponent<Image>();
        MinimalTechUI.Solid(image, MinimalTechUI.Surface);
        image.raycastTarget = false;
        completionText = FieldUI.Text(banner.transform, "Completion message", "", 25, .04f, .08f, .96f, .92f);
        completionText.textWrappingMode = TextWrappingModes.NoWrap;
        completionText.fontStyle = FontStyles.Bold;
        completionText.alignment = TextAlignmentOptions.Center;
        completionText.color = MinimalTechUI.Success;
        completionText.font = MinimalTechUI.Font;
        completionText.raycastTarget = false;
        completionGroup = banner.AddComponent<CanvasGroup>();
        completionGroup.blocksRaycasts = false;
        completionGroup.interactable = false;
        banner.transform.SetAsLastSibling();
        banner.SetActive(false);
    }

    private void TrackCompletion(CooperativeIncident mission)
    {
        if (completionIncident != mission.IncidentNumber)
        {
            completionIncident = mission.IncidentNumber;
            completionStep = mission.CurrentStep;
            completionIp = mission.TrackerState == IpTrackerPhase.Granted;
            completionTrace = mission.TraceNodeLocated;
            completionRouting = mission.RoutingValidated;
            completionCircuit = mission.CircuitValidated;
            pendingCompletion = null;
            HideCompletionBanner();
            return;
        }
        if (mission.CurrentStep > completionStep && mission.TryGetStepAt(completionStep, out var previous) && previous.HasMinigame)
        {
            pendingCompletion = previous.minigame.kind == MinigameKind.BruteForce ? "ACCESO RESTAURADO" :
                previous.minigame.kind == MinigameKind.Memory ? "SECUENCIA VALIDADA" :
                mission.IsPhishing ? "ANÁLISIS CONFIRMADO" : "EVIDENCIA VALIDADA";
        }
        completionStep = mission.CurrentStep;
        bool ip = mission.TrackerState == IpTrackerPhase.Granted;
        bool trace = mission.TraceNodeLocated;
        bool routing = mission.RoutingValidated;
        bool circuit = mission.CircuitValidated;
        if (ip && !completionIp) pendingCompletion = "ACCESO RESTAURADO";
        if (trace && !completionTrace) pendingCompletion = "RASTREO COMPLETADO";
        if (routing && !completionRouting) pendingCompletion = "CONEXIONES RESTAURADAS";
        if (circuit && !completionCircuit) pendingCompletion = "CIRCUITO REPARADO";
        completionIp = ip;
        completionTrace = trace;
        completionRouting = routing;
        completionCircuit = circuit;
        if (visible && pendingCompletion != null && completionGroup != null)
        {
            completionText.text = pendingCompletion;
            completionUntil = Time.unscaledTime + 1.35f;
            completionGroup.gameObject.SetActive(true);
            completionGroup.transform.SetAsLastSibling();
            pendingCompletion = null;
        }
        if (completionGroup == null || !completionGroup.gameObject.activeSelf) return;
        float remaining = completionUntil - Time.unscaledTime;
        if (remaining <= 0f) { HideCompletionBanner(); return; }
        float alpha = Mathf.Min(1f, (1.35f - remaining) * 6f, remaining * 5f);
        completionGroup.alpha = alpha;
        title.alpha = 1f - alpha;
        float scale = Mathf.Lerp(.93f, 1f, Mathf.Clamp01((1.35f - remaining) * 5f));
        completionGroup.transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void HideCompletionBanner()
    {
        if (completionGroup == null) return;
        completionGroup.gameObject.SetActive(false);
        title.alpha = 1f;
    }

    private void Build()
    {
        var canvas=UIFactory.CreateCanvas("Mission HUD and tablet",transform,250,new Vector2(1920,1080));
        overlayRoot=canvas.transform;
        gameObject.AddComponent<MissionHudView>().Build(canvas.transform);
        hudPanel=UIFactory.CreatePanel("HUD",canvas.transform,new Vector2(.025f,.89f),new Vector2(.46f,.975f),new Color(.015f,.03f,.05f,.72f),0,currentSkin);
        hudPanel.GetComponent<Image>().raycastTarget=false;
        hud=Text(hudPanel.transform,"",.025f,.08f,.95f,.86f,20);
        controls=Text(canvas.transform,"TAB Tablet   ·   F2 Chat   ·   F3 Equipo   ·   ESC Menu",.37f,.018f,.61f,.065f,18);
        controls.alignment=TextAlignmentOptions.BottomRight;
        toast=Text(canvas.transform,"",.16f,.72f,.68f,.08f,24);toast.color=currentSkin.titleColor;
        panel=UIFactory.CreatePanel("Tablet screen",canvas.transform,new Vector2(.09f,.08f),new Vector2(.91f,.92f),currentSkin.panelBackground,0,currentSkin);
        panelRect=panel.GetComponent<RectTransform>(); group=panel.AddComponent<CanvasGroup>();
        title=Text(panel.transform,"TABLET",.04f,.94f,.84f,.055f,26);title.color=currentSkin.titleColor;
        Button(panel.transform,"X",.93f,.945f,.04f,.045f,()=>Open(false));
        string[] tabLabels={"OPERACIONES","TICKETS","HISTORIAL","TUTORIAL"};
        for(int i=0;i<tabs.Length;i++){int target=i;tabs[i]=Button(panel.transform,tabLabels[i],.04f+i*.23f,.87f,.21f,.055f,()=>{page=target;localNotice=null;});CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TABLET_TAB_"+i,tabs[i].GetComponent<RectTransform>());}
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TABLET_TABS",tabs[0].GetComponent<RectTransform>());
        var scrollGo=new GameObject("Scrollable content",typeof(RectTransform),typeof(ScrollRect)); scrollGo.transform.SetParent(panel.transform,false);
        var sr=scrollGo.GetComponent<RectTransform>(); sr.anchorMin=new Vector2(.04f,.28f);sr.anchorMax=new Vector2(.62f,.83f);sr.offsetMin=sr.offsetMax=Vector2.zero;
        scrollGo.AddComponent<RectMask2D>(); var bg=scrollGo.AddComponent<Image>();bg.color=new Color(0,0,0,.1f);
        var content=new GameObject("Content",typeof(RectTransform),typeof(ContentSizeFitter));content.transform.SetParent(scrollGo.transform,false);
        var cr=content.GetComponent<RectTransform>();cr.anchorMin=new Vector2(0,1);cr.anchorMax=Vector2.one;cr.pivot=new Vector2(.5f,1);cr.offsetMin=cr.offsetMax=Vector2.zero;
        body=content.AddComponent<TextMeshProUGUI>();body.fontSize=23;body.color=currentSkin.bodyColor;body.richText=false;body.raycastTarget=false;body.alignment=TextAlignmentOptions.TopLeft;body.margin=new Vector4(12f,8f,12f,8f);body.lineSpacing=4f;
        var tabletFont=Resources.Load<TMP_FontAsset>("FieldTerminalMono");if(tabletFont!=null)body.font=tabletFont;else if(currentSkin.font!=null)body.font=currentSkin.font;
        content.GetComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        var scroll=scrollGo.GetComponent<ScrollRect>();scroll.viewport=sr;scroll.content=cr;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=35;
        bodyViewport=scrollGo;
        for(int i=0;i<4;i++) options[i]=Button(panel.transform,"",.65f,.71f-i*.11f,.31f,.095f,()=>{});
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TABLET_OPTION_0",options[0].GetComponent<RectTransform>());
        primary=Button(panel.transform,"",.65f,.17f,.31f,.075f,()=>primaryAction?.Invoke());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TABLET_PRIMARY_ACTION",primary.GetComponent<RectTransform>());
        secondary=Button(panel.transform,"",.65f,.07f,.31f,.075f,()=>secondaryAction?.Invoke());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TABLET_SECONDARY_ACTION",secondary.GetComponent<RectTransform>());
        hint=Button(panel.transform,"Pista",.65f,.27f,.31f,.055f,()=>Mission.RequestHint());
        identifier=Input(panel.transform,.04f,.17f,.57f,.07f,"Identificador",32);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TABLET_IDENTIFIER_INPUT",identifier.GetComponent<RectTransform>());
        error=Text(panel.transform,"",.04f,.12f,.57f,.045f,20);error.color=currentSkin.errorColor;
        var bar=UIFactory.CreatePanel("Progress",panel.transform,new Vector2(.04f,.08f),new Vector2(.61f,.11f),new Color(.1f,.15f,.2f),0,currentSkin);
        var fill=UIFactory.CreatePanel("Fill",bar.transform,Vector2.zero,Vector2.one,currentSkin.titleColor,0,currentSkin);progress=fill.GetComponent<Image>();
        progressLabel=Text(bar.transform,"",.01f,0,.98f,1,18);progressLabel.alignment=TextAlignmentOptions.Center;FieldUI.FitText(progressLabel,18,15);
        form=UIFactory.CreatePanel("Ticket draft",panel.transform,new Vector2(.04f,.28f),new Vector2(.96f,.83f),currentSkin.panelBackground,0,currentSkin);
        Text(form.transform,"TU DIAGNÓSTICO · elige cada decisión",.02f,.87f,.55f,.11f,23);
        Text(form.transform,"EVIDENCIAS · selección múltiple",.60f,.87f,.38f,.11f,23);
        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            float x = .02f + (i % 2) * .285f;
            float y = .48f - (i / 2) * .32f;
            fields[i] = Button(form.transform, "", x, y, .265f, .29f, () =>
            {
                if (idx == 0) diagnosis = (diagnosis + 1) % 3;
                else if (idx == 1) severity = (severity + 1) % 3;
                else if (idx == 2) recommendation = (recommendation + 1) % 3;
                else system = (system + 1) % 2;
            });
            evidence[i] = Button(form.transform, "", .60f, .66f - i * .18f, .38f, .15f, () => evidenceMask ^= 1 << idx);
        }
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TICKET_FIELD_DIAGNOSIS",fields[0].GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TICKET_FIELD_SEVERITY",fields[1].GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TICKET_FIELD_RECOMMENDATION",fields[2].GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TICKET_FIELD_SYSTEM",fields[3].GetComponent<RectTransform>());
        var evidenceGroup=new GameObject("TicketEvidenceGroup",typeof(RectTransform));evidenceGroup.transform.SetParent(form.transform,false);
        var egr=evidenceGroup.GetComponent<RectTransform>();egr.anchorMin=new Vector2(.60f,.12f);egr.anchorMax=new Vector2(.98f,.81f);egr.offsetMin=egr.offsetMax=Vector2.zero;
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TICKET_EVIDENCES",egr);
        comment=Input(form.transform,.02f,.015f,.55f,.105f,"Comentario opcional",128);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TICKET_COMMENT_INPUT",comment.GetComponent<RectTransform>());
        panel.SetActive(false);
        var memoryRoot = new GameObject("Phishing Memory", typeof(RectTransform));
        memoryRoot.transform.SetParent(panel.transform, false);
        var memoryRect = memoryRoot.GetComponent<RectTransform>();
        memoryRect.anchorMin = new Vector2(.02f,.01f); memoryRect.anchorMax = new Vector2(.98f,.85f);
        memoryRect.offsetMin = memoryRect.offsetMax = Vector2.zero;
        memoryView = memoryRoot.AddComponent<PhishingMemoryView>();
        memoryView.Build(() => Open(false));
        memoryRoot.SetActive(false);
        var bruteRoot = new GameObject("Brute Force", typeof(RectTransform));
        bruteRoot.transform.SetParent(panel.transform, false);
        var bruteRect = bruteRoot.GetComponent<RectTransform>();
        bruteRect.anchorMin = new Vector2(.02f,.01f); bruteRect.anchorMax = new Vector2(.98f,.85f);
        bruteRect.offsetMin = bruteRect.offsetMax = Vector2.zero;
        bruteView = bruteRoot.AddComponent<BruteForceView>();
        bruteView.Build(() => Open(false));
        bruteRoot.SetActive(false);
        var sqlRoot=new GameObject("SQL request diagnosis",typeof(RectTransform));sqlRoot.transform.SetParent(panel.transform,false);
        var srq=(RectTransform)sqlRoot.transform;srq.anchorMin=new Vector2(.02f,.01f);srq.anchorMax=new Vector2(.98f,.85f);srq.offsetMin=srq.offsetMax=Vector2.zero;
        sqlView=sqlRoot.AddComponent<SqlDiagnosisView>();sqlView.Build(()=>{page=1;showDetails=false;});sqlRoot.SetActive(false);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("SQL_DIAGNOSIS_PANEL",sqlRoot.GetComponent<RectTransform>());
        var reportRoot=new GameObject("Incident report cards",typeof(RectTransform));reportRoot.transform.SetParent(panel.transform,false);
        var rr=(RectTransform)reportRoot.transform;rr.anchorMin=new Vector2(.04f,.33f);rr.anchorMax=new Vector2(.96f,.83f);rr.offsetMin=rr.offsetMax=Vector2.zero;
        reportView=reportRoot.AddComponent<IncidentReportView>();reportView.Build();reportRoot.SetActive(false);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("ADMIN_REPORT_CARDS",rr);
        detailsButton=CyberIncidentUI.Button(panel.transform,"Report details","Ver detalles",new Vector2(.04f,.275f),new Vector2(.27f,.325f),()=>showDetails=!showDetails);
        detailsButton.gameObject.SetActive(false);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("TABLET_REPORT_DETAILS",detailsButton.GetComponent<RectTransform>());
        var mailRoot=new GameObject("Phishing Mail Inspector",typeof(RectTransform));mailRoot.transform.SetParent(panel.transform,false);
        var mr=(RectTransform)mailRoot.transform;mr.anchorMin=new Vector2(.02f,.02f);mr.anchorMax=new Vector2(.98f,.85f);mr.offsetMin=mr.offsetMax=Vector2.zero;
        mailView=mailRoot.AddComponent<PhishingInspectionView>();mailView.Build();mailRoot.SetActive(false);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("PHISHING_INSPECT_PANEL",mailRoot.GetComponent<RectTransform>());
        traceRoot=new GameObject("Signal Trace",typeof(RectTransform));traceRoot.transform.SetParent(panel.transform,false);
        var traceRect=(RectTransform)traceRoot.transform;traceRect.anchorMin=new Vector2(.02f,.01f);traceRect.anchorMax=new Vector2(.98f,.85f);traceRect.offsetMin=traceRect.offsetMax=Vector2.zero;
        traceView=traceRoot.AddComponent<SignalTraceView>();traceView.Build();traceRoot.SetActive(false);
        routingRoot=new GameObject("Network Routing",typeof(RectTransform));routingRoot.transform.SetParent(panel.transform,false);
        var routingRect=(RectTransform)routingRoot.transform;routingRect.anchorMin=new Vector2(.02f,.01f);routingRect.anchorMax=new Vector2(.98f,.85f);routingRect.offsetMin=routingRect.offsetMax=Vector2.zero;
        routingView=routingRoot.AddComponent<NetworkRoutingView>();routingView.Build();routingRoot.SetActive(false);
        circuitRoot=new GameObject("Circuit Repair",typeof(RectTransform));circuitRoot.transform.SetParent(panel.transform,false);
        var circuitRect=(RectTransform)circuitRoot.transform;circuitRect.anchorMin=new Vector2(.02f,.01f);circuitRect.anchorMax=new Vector2(.98f,.85f);circuitRect.offsetMin=circuitRect.offsetMax=Vector2.zero;
        circuitView=circuitRoot.AddComponent<CircuitRepairView>();circuitView.Build();circuitRoot.SetActive(false);
        // Reuse the existing IP Tracker inside the local tablet panel; no external canvas.
        ipRoot=new GameObject("IP Tracker",typeof(RectTransform));ipRoot.transform.SetParent(panel.transform,false);
        var ipRect=(RectTransform)ipRoot.transform;ipRect.anchorMin=new Vector2(.02f,.01f);ipRect.anchorMax=new Vector2(.98f,.85f);
        ipRect.offsetMin=ipRect.offsetMax=Vector2.zero;
        ipTrackerView=ipRoot.AddComponent<IpTrackerView>();ipTrackerView.Build();ipRoot.SetActive(false);
        BuildDesign();
        BuildCompletionBanner();
        CyberDefense.Tutorial.TutorialDirector.EnsureExists();
    }
}
