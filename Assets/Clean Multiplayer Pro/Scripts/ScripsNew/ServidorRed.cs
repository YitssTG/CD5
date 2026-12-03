using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class ServidorRed : NetworkBehaviour
{
    public enum EstadoServidor { Normal, Hackeado, Reparado }

    [Networked]
    public EstadoServidor EstadoActual { get; set; } = EstadoServidor.Normal;

    [Networked]
    public int CodigoMitigacion { get; set; }

    // Optional explicit references. With empty lists, discover only named indicators.
    [SerializeField] private Renderer[] indicadoresVisuales;
    [SerializeField] private Light[] lucesIndicadoras;
    [SerializeField, Min(0.1f)] private float frecuenciaPulso = 0.8f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
    private static readonly Color Verde = new Color32(55, 220, 115, 255);
    private static readonly Color Rojo = new Color32(255, 55, 65, 255);
    private static readonly Color Ambar = new Color32(255, 176, 32, 255);

    private enum VisualState { Normal, Alert, Contained, Resolved }
    private sealed class MaterialSlot
    {
        public Renderer renderer;
        public int index;
        public int colorId;
        public bool emission;
        public MaterialPropertyBlock original;
    }
    private sealed class LightSlot
    {
        public Light light;
        public Color originalColor;
        public float originalIntensity;
    }
    private readonly List<MaterialSlot> slots = new List<MaterialSlot>();
    private readonly List<LightSlot> lights = new List<LightSlot>();
    private MaterialPropertyBlock block;
    private CooperativeIncident lastMission;
    private int lastIncident = -1;
    private float nextTargetCheck;
    private bool isMissionTarget;
    private bool hasVisual;
    private VisualState lastVisual;
    private Color currentColor;
    private float currentStrength = 1f;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
        var renderers = indicadoresVisuales != null && indicadoresVisuales.Length > 0
            ? indicadoresVisuales : GetComponentsInChildren<Renderer>(true);
        bool explicitRenderers = indicadoresVisuales != null && indicadoresVisuales.Length > 0;
        foreach (var r in renderers)
        {
            if (r == null) continue;
            var materials = r.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                var material = materials[i];
                if (material == null) continue;
                if (explicitRenderers || IsIndicator(r.name) || IsIndicator(material.name))
                    AddSlot(r, i, material);
            }
        }
        bool explicitLights = lucesIndicadoras != null && lucesIndicadoras.Length > 0;
        var candidates = explicitLights ? lucesIndicadoras : GetComponentsInChildren<Light>(true);
        foreach (var light in candidates)
        {
            if (light == null || (!explicitLights && !IsIndicator(light.name))) continue;
            if (lights.Exists(x => x.light == light)) continue;
            lights.Add(new LightSlot { light = light, originalColor = light.color, originalIntensity = light.intensity });
        }
        // Legacy fallback: only the first material of the original root renderer,
        // and only when no dedicated indicator was found.
        if (slots.Count == 0 && lights.Count == 0)
        {
            var root = GetComponent<MeshRenderer>();
            if (root != null)
            {
                var materials = root.sharedMaterials;
                if (materials.Length > 0 && materials[0] != null) AddSlot(root, 0, materials[0]);
            }
        }
    }

    private static bool IsIndicator(string value)
    {
        var name = value.ToLowerInvariant();
        return System.Text.RegularExpressions.Regex.IsMatch(name, @"(^|[^a-z])(led[0-9]*|indicator[0-9]*|indicador[0-9]*|statuslight|status_light)([^a-z]|$)");
    }

    private void AddSlot(Renderer r, int index, Material material)
    {
        if (slots.Exists(x => x.renderer == r && x.index == index)) return;
        int color = material.HasProperty(BaseColorId) ? BaseColorId : material.HasProperty(ColorId) ? ColorId : -1;
        bool emission = material.HasProperty(EmissionId) && material.IsKeywordEnabled("_EMISSION");
        if (color == -1 && !emission) return;
        var original = new MaterialPropertyBlock();
        r.GetPropertyBlock(original, index);
        slots.Add(new MaterialSlot { renderer = r, index = index, colorId = color, emission = emission, original = original });
    }

    public override void Spawned()
    {
        ActualizarColorVisual();
    }

    public override void Render()
    {
        ActualizarColorVisual();
    }

    // --- SOLUCIÓN ERROR 1: Usamos RPC para que todos vean los cambios ---
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_RecibirAtaquePentester(RpcInfo info = default)
    {
        if (!CanAct(info.Source, RoleType.Pentester)) return;

        if (EstadoActual == EstadoServidor.Normal)
        {
            CodigoMitigacion = Random.Range(1000, 9999);
            EstadoActual = EstadoServidor.Hackeado;
            Debug.Log($"<color=red>⚠️ ATAQUE EXITOSO:</color> El servidor está comprometido.");
            Debug.Log($"<color=yellow>🔑 CÓDIGO DE MITIGACIÓN:</color> {CodigoMitigacion}");
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_IntentarReparar(int codigoIngresado, RpcInfo info = default)
    {
        if (!CanAct(info.Source, RoleType.Admin)) return;

        if (EstadoActual == EstadoServidor.Hackeado)
        {
            if (codigoIngresado == CodigoMitigacion)
            {
                EstadoActual = EstadoServidor.Reparado;
                Debug.Log("<color=green>🛡️ SISTEMA RESTAURADO:</color> El parche ha sido aplicado.");
            }
            else
            {
                Debug.Log("<color=orange>❌ ERROR DE PARCHE:</color> El código no coincide.");
            }
        }
    }

    private bool CanAct(PlayerRef sender, RoleType role)
    {
        // Keep the original prototype for other scenes; it cannot bypass the cooperative mission.
        if (CooperativeIncident.Instance != null) return false;
        var roles = RoleManager.Instance;
        return roles != null && roles.IsOnline && roles.GameStarted && roles.GetRole(sender) == role;
    }

    private VisualState GetVisualState()
    {
        var mission = CooperativeIncident.Instance;
        if (mission != null && mission.IsOnline)
        {
            // Existing mission supports exactly one server. Never broadcast its
            // global Stage to unrelated servers in a multi-server scene.
            if (lastMission != mission || lastIncident != mission.IncidentNumber || Time.unscaledTime >= nextTargetCheck)
            {
                lastMission = mission;
                lastIncident = mission.IncidentNumber;
                nextTargetCheck = Time.unscaledTime + 1f;
                isMissionTarget = mission.FindTerminal(RoleType.Pentester) == transform;
            }
            if (isMissionTarget)
            {
                switch (mission.Stage)
                {
                    case IncidentStage.Alert:
                    case IncidentStage.Investigating:
                    case IncidentStage.Diagnosed:
                    case IncidentStage.Reported:
                        return VisualState.Alert;
                    case IncidentStage.Contained:
                    case IncidentStage.Verification:
                        return VisualState.Contained;
                    case IncidentStage.Resolved:
                        return VisualState.Resolved;
                    default:
                        return VisualState.Normal;
                }
            }
        }
        else
        {
            lastMission = null;
            lastIncident = -1;
            isMissionTarget = false;
        }
        // Preserve legacy prototype state when no applicable mission exists.
        switch (EstadoActual)
        {
            case EstadoServidor.Hackeado: return VisualState.Alert;
            case EstadoServidor.Reparado: return VisualState.Resolved;
            default: return VisualState.Normal;
        }
    }

    private void ActualizarColorVisual()
    {
        if (slots.Count == 0 && lights.Count == 0) return;
        var state = GetVisualState();
        Color target = state == VisualState.Alert ? Rojo : state == VisualState.Contained ? Ambar : Verde;
        float strength = state == VisualState.Alert
            ? 0.65f + 0.35f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f * frecuenciaPulso))
            : 1f;
        float blend = 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime);
        if (!hasVisual)
        {
            currentColor = target;
            currentStrength = strength;
            hasVisual = true;
        }
        else
        {
            if (state == lastVisual && state != VisualState.Alert &&
                Mathf.Abs(currentColor.r - target.r) < 0.001f &&
                Mathf.Abs(currentColor.g - target.g) < 0.001f && Mathf.Abs(currentColor.b - target.b) < 0.001f && Mathf.Abs(currentStrength - strength) < 0.001f)
                return;
            currentColor = Color.Lerp(currentColor, target, blend);
            currentStrength = Mathf.Lerp(currentStrength, strength, blend);
        }
        lastVisual = state;
        Color tint = new Color(currentColor.r * currentStrength, currentColor.g * currentStrength,
            currentColor.b * currentStrength, currentColor.a);
        foreach (var slot in slots)
        {
            if (slot.renderer == null) continue;
            slot.renderer.GetPropertyBlock(block, slot.index);
            if (block.isEmpty) slot.renderer.GetPropertyBlock(block);
            if (slot.colorId != -1) block.SetColor(slot.colorId, tint);
            if (slot.emission) block.SetColor(EmissionId, tint * 1.5f);
            slot.renderer.SetPropertyBlock(block, slot.index);
        }
        foreach (var slot in lights)
        {
            if (slot.light == null) continue;
            slot.light.color = currentColor;
            slot.light.intensity = slot.originalIntensity * currentStrength;
        }
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        foreach (var slot in slots)
            if (slot.renderer != null) slot.renderer.SetPropertyBlock(slot.original.isEmpty ? null : slot.original, slot.index);
        foreach (var slot in lights)
        {
            if (slot.light == null) continue;
            slot.light.color = slot.originalColor;
            slot.light.intensity = slot.originalIntensity;
        }
        hasVisual = false;
        lastMission = null;
        lastIncident = -1;
        isMissionTarget = false;
    }
}
