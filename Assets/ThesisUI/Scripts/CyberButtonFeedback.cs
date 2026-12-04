using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CyberDefense.UI
{
    // Local presentation only: no network state or gameplay timing changes.
    [RequireComponent(typeof(Button))]
    public sealed class CyberButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler, IPointerClickHandler
    {
        Button button; Outline outline; bool hovered,selected,pressed;
        float glow,clickPulse;
        public bool MinimalStyle { get; set; }
        static float lastClickAt = -1f;
        const string ClickAudioObjectName = "Cyber UI click audio";
        void Awake()
        {
            button=GetComponent<Button>();outline=gameObject.AddComponent<Outline>();
            outline.effectDistance=new Vector2(1,-1);outline.useGraphicAlpha=true;
            outline.effectColor=new Color(.22f,.8f,.91f,0);
        }
        void OnDisable(){transform.localScale=Vector3.one;hovered=selected=pressed=false;}
        void Update()
        {
            bool active=button.IsInteractable();
            clickPulse=Mathf.MoveTowards(clickPulse,0,Time.unscaledDeltaTime*5);
            float target=active&&(hovered||selected)?1:0;
            glow=Mathf.Lerp(glow,Mathf.Max(target,clickPulse),1-Mathf.Exp(-18*Time.unscaledDeltaTime));
            outline.effectColor = MinimalStyle
                ? Color.Lerp(MinimalTechUI.Border, MinimalTechUI.Accent, glow * .45f)
                : new Color(.22f,.8f,.91f,glow*.7f);
            float scale=active&&pressed?.975f:active&&(hovered||selected)?1.012f:1;
            transform.localScale=Vector3.Lerp(transform.localScale,Vector3.one*scale,1-Mathf.Exp(-22*Time.unscaledDeltaTime));
        }
        public void OnPointerEnter(PointerEventData e)=>hovered=true;
        public void OnPointerExit(PointerEventData e){hovered=false;pressed=false;}
        public void OnPointerDown(PointerEventData e){if(e.button==PointerEventData.InputButton.Left)pressed=true;}
        public void OnPointerUp(PointerEventData e)=>pressed=false;
        public void OnSelect(BaseEventData e)=>selected=true;
        public void OnDeselect(BaseEventData e){selected=false;pressed=false;}
        public void OnPointerClick(PointerEventData e)
        {
            if (button == null || !button.IsInteractable()) return;
            clickPulse = 1;
            if (Time.unscaledTime - lastClickAt < .06f) return;
            var cfg = MissionPresentationConfig.Load();
            AudioClip clip = cfg != null ? (cfg.touchBeep != null ? cfg.touchBeep : cfg.click) : null;
            if (clip == null) return;
            var uiAudio = GetClickAudioSource();
            if (uiAudio == null) return;
            lastClickAt = Time.unscaledTime;
            uiAudio.PlayOneShot(clip, .20f);
        }

        AudioSource GetClickAudioSource()
        {
            var canvas = GetComponentInParent<Canvas>();
            var host = canvas != null ? canvas.transform : transform;
            var audioObject = host.Find(ClickAudioObjectName);
            if (audioObject == null)
            {
                var child = new GameObject(ClickAudioObjectName);
                child.transform.SetParent(host, false);
                audioObject = child.transform;
            }

            // Unity's destroyed components can be non-null to C# operators such as ?? .
            // Use Unity's null check and keep the click source separate from Voice and tutorial audio.
            var source = audioObject.GetComponent<AudioSource>();
            if (source == null) source = audioObject.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.outputAudioMixerGroup = CyberAudioSettings.GetGroup(CyberAudioChannel.SFX);
            return source;
        }
    }
}
