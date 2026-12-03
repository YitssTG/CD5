using UnityEngine;
using TMPro;
using UnityEngine.UI;
namespace CyberDefense.UI
{
    public partial class CyberFrontEnd
    {
        partial void DrawPage(int next){if(next==1)Menu();else if(next==2)Profile();else if(next==3)Rooms();else if(next==4)Roles();else if(next==5)Briefing();else Welcome();}
        void Menu()
        {
            Text(content,"Eyebrow","CENTRO DE CONTROL",14,0,.84f,.6f,.92f,Cyan).characterSpacing=4;
            Text(content,"Title","PROTEGE\n<color=#38CDE8>EL SISTEMA.</color>",64,0,.55f,.65f,.83f,White);
            Text(content,"Description","Dos operadores. Una misión.\nDefiende la infraestructura crítica.",20,0,.39f,.52f,.53f,Muted);
            Button("Play","JUGAR COOPERATIVO  ›",content,0,.27f,.4f,.36f,()=>Show(2),true);
            Button("Settings","CONFIGURACIÓN",content,0,.17f,.4f,.255f,Settings);
            Button("Credits","CRÉDITOS",content,0,.07f,.4f,.155f,()=>Info("Créditos","Cyber Defense\nProyecto de tesis · Simulación educativa cooperativa"));
            Button("Exit","SALIR",content,0,-.03f,.4f,.055f,()=>{
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            });
            var card=Panel(content,"Infrastructure",new Vector2(.60f,.17f),new Vector2(1,.60f));
            var icon=CyberIncidentUI.Icon(card.transform,"server",new Vector2(.38f,.37f),new Vector2(.62f,.80f),Cyan);
            Text(card.transform,"Live","CENTRO DE DATOS",18,.08f,.20f,.92f,.35f,White,TextAlignmentOptions.Center);
            Text(card.transform,"Caption","Escenario de operaciones · En línea",14,.08f,.08f,.92f,.2f,Green,TextAlignmentOptions.Center);
        }
        void Info(string title,string message)
        {
            foreach(Transform child in content){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            Heading("CYBER DEFENSE",title);Text(content,"Info",message,23,0,.35f,1,.72f,Muted);
            Button("Back","‹ Volver",content,0,.10f,.32f,.20f,()=>Show(1),true);
            AnimateScreen();
        }
        void Settings()
        {
            foreach(Transform child in content){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            Heading("CYBER DEFENSE","Configuración");
            Text(content,"QualityLabel","Calidad gráfica",18,0,.64f,.36f,.71f,White);
            Button("Quality",QualitySettings.names[QualitySettings.GetQualityLevel()],content,0,.54f,.36f,.63f,()=>{
                QualitySettings.SetQualityLevel((QualitySettings.GetQualityLevel()+1)%QualitySettings.names.Length,true);
                content.Find("Quality/Label").GetComponent<TMP_Text>().text=QualitySettings.names[QualitySettings.GetQualityLevel()];
            });
            Button("ResetAudio","Restaurar audio",content,0,.38f,.36f,.47f,CyberAudioSettings.ResetToDefaults);
            Button("Back","‹ Volver",content,0,.10f,.32f,.20f,()=>Show(1),true);

            var channels=new[]{(CyberAudioChannel.Master,"Volumen general"),(CyberAudioChannel.SFX,"Efectos (SFX)"),(CyberAudioChannel.Music,"Música"),(CyberAudioChannel.Ambience,"Ambiente"),(CyberAudioChannel.Voice,"Voz (recepción)"),(CyberAudioChannel.Instructor,"Instructor")};
            var sliders=new Slider[channels.Length];
            var valueLabels=new TMP_Text[channels.Length];
            bool syncing=false;
            for(int i=0;i<channels.Length;i++)
            {
                int idx=i;
                var ch=channels[i].Item1;
                float top=.78f-i*.115f;
                Text(content,"AudioLabel_"+ch,channels[i].Item2,17,.44f,top-.04f,.78f,top+.02f,White);
                valueLabels[i]=Text(content,"AudioValue_"+ch,"100%",15,.80f,top-.04f,1f,top+.02f,Cyan,TextAlignmentOptions.Right);
                var go=Rect("AudioSlider_"+ch,content,new Vector2(.44f,top-.095f),new Vector2(1f,top-.045f));
                var slider=go.AddComponent<Slider>();
                var track=Panel(go.transform,"Track",new Vector2(0,.35f),new Vector2(1,.65f),false);track.GetComponent<Image>().color=Muted;
                var handle=Panel(go.transform,"Handle",Vector2.zero,Vector2.one,false);handle.GetComponent<Image>().color=Cyan;
                slider.fillRect=handle.GetComponent<RectTransform>();slider.minValue=0f;slider.maxValue=1f;
                float current=CyberAudioSettings.GetVolume(ch);
                slider.SetValueWithoutNotify(current);
                valueLabels[i].text=current<=0.0001f?"Silenciado":$"{Mathf.RoundToInt(current*100f)}%";
                slider.onValueChanged.AddListener(v=>{
                    if(syncing)return;
                    CyberAudioSettings.SetVolume(ch,v);
                    valueLabels[idx].text=v<=0.0001f?"Silenciado":$"{Mathf.RoundToInt(v*100f)}%";
                });
                sliders[i]=slider;
            }
            refresh=()=>{
                syncing=true;
                for(int i=0;i<channels.Length;i++)
                {
                    if(sliders[i]==null)continue;
                    float v=CyberAudioSettings.GetVolume(channels[i].Item1);
                    if(Mathf.Abs(sliders[i].value-v)>0.001f)
                    {
                        sliders[i].SetValueWithoutNotify(v);
                        valueLabels[i].text=v<=0.0001f?"Silenciado":$"{Mathf.RoundToInt(v*100f)}%";
                    }
                }
                syncing=false;
            };
            AnimateScreen();
        }
    }
}
