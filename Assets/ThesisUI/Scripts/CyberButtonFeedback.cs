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
        static AudioSource uiAudio;
        static float lastClickAt = -1f;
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
            outline.effectColor=new Color(.22f,.8f,.91f,glow*.7f);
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
            if (!button.IsInteractable()) return;
            clickPulse = 1;
            if (Time.unscaledTime - lastClickAt < .06f) return;
            var cfg = MissionPresentationConfig.Load();
            AudioClip clip = cfg != null ? (cfg.touchBeep != null ? cfg.touchBeep : cfg.click) : null;
            if (clip == null) return;
            if (uiAudio == null)
            {
                var canvas = GetComponentInParent<Canvas>();
                var host = canvas != null ? canvas.gameObject : gameObject;
                uiAudio = host.GetComponent<AudioSource>() ?? host.AddComponent<AudioSource>();
                uiAudio.playOnAwake = false;
                uiAudio.spatialBlend = 0f;
                uiAudio.outputAudioMixerGroup = CyberAudioSettings.GetGroup(CyberAudioChannel.SFX);
            }
            lastClickAt = Time.unscaledTime;
            uiAudio.PlayOneShot(clip, .20f);
        }
    }
}
