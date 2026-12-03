using AvocadoShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace CyberDefense.UI
{
    public partial class CyberFrontEnd
    {
        string operatorName=""; GameObject previewRoot; RenderTexture previewTexture; RawImage avatarView; TMP_Text avatarLabel;
        TMP_InputField Input(Transform parent,string name,string value,string placeholder,float x,float y,float x2,float y2,int limit)
        {
            var go=Panel(parent,name,new Vector2(x,y),new Vector2(x2,y2));go.GetComponent<Image>().color=new Color(.6f,.75f,.85f);
            var field=go.AddComponent<TMP_InputField>();var area=Rect("Viewport",go.transform,new Vector2(.035f,.08f),new Vector2(.965f,.92f));area.AddComponent<RectMask2D>();
            var text=Text(area.transform,"Text","",20,0,0,1,1,White);text.richText=false;
            field.textViewport=area.GetComponent<RectTransform>();field.textComponent=(TextMeshProUGUI)text;
            field.placeholder=Text(area.transform,"Placeholder",placeholder,20,0,0,1,1,Muted);field.characterLimit=limit;field.lineType=TMP_InputField.LineType.SingleLine;field.text=value;
            return field;
        }
        void Profile()
        {
            // Warm the room connection while the operator chooses name and avatar.
            FusionConnection.Instance?.ConnectToRunner();
            Heading("IDENTIFICACIÓN","Perfil del operador");
            var left=Panel(content,"Identity",new Vector2(0,.12f),new Vector2(.49f,.74f));
            Text(left.transform,"Label","NOMBRE DE USUARIO",16,.055f,.79f,.95f,.90f,White);
            var name=Input(left.transform,"OperatorName",operatorName,"Ej. Operador01",.055f,.60f,.945f,.77f,20);
            name.onValueChanged.AddListener(value=>operatorName=value);
            Text(left.transform,"Help","Tu equipo te identificará con este nombre.",18,.055f,.40f,.945f,.58f,Muted);
            notice=Text(left.transform,"Validation","",15,.055f,.30f,.945f,.40f,Amber);
            Button("Continue","CONTINUAR  ›",left.transform,.055f,.17f,.945f,.30f,()=>{
                if(string.IsNullOrWhiteSpace(operatorName)){notice.text="Escribe un nombre para continuar.";name.ActivateInputField();return;}
                var connection=FusionConnection.Instance;if(connection==null){notice.text="Esperando al sistema de conexión…";return;}
                operatorName=operatorName.Trim();connection.nameField.text=operatorName;connection._playerName=operatorName;
                Show(3);connection.ConnectToRunner();
            },true);
            Button("Back","‹ Volver",left.transform,.055f,.02f,.945f,.15f,()=>Show(1));
            var right=Panel(content,"Avatar",new Vector2(.51f,.12f),new Vector2(1,.74f));
            avatarView=Rect("Character3D",right.transform,new Vector2(.08f,.22f),new Vector2(.92f,.98f)).AddComponent<RawImage>();avatarView.raycastTarget=false;
            avatarLabel=Text(right.transform,"CharacterName","",18,.1f,.13f,.9f,.23f,White,TextAlignmentOptions.Center);
            Button("PreviousAvatar","‹",right.transform,.32f,.02f,.47f,.13f,()=>ChangeAvatar(-1));
            Button("NextAvatar","›",right.transform,.53f,.02f,.68f,.13f,()=>ChangeAvatar(1));
            CreatePreview();
        }
        void ChangeAvatar(int delta)
        {
            var data=FusionConnection.Instance.characterScriptableObject;if(data.characters.Count==0)return;
            int i=(data.GetSelectedCharacterIndex+delta+data.characters.Count)%data.characters.Count;
            data.SaveSelectedCharacter(data.characters[i]);CreatePreview();
        }
        void CreatePreview()
        {
            ClearPreview();var data=FusionConnection.Instance?.characterScriptableObject;if(data==null||data.characters.Count==0)return;
            var selected=data.characters[Mathf.Clamp(data.GetSelectedCharacterIndex,0,data.characters.Count-1)];
            previewRoot=new GameObject("Operator preview stage");previewRoot.transform.position=new Vector3(1000,1000,1000);
            var model=Instantiate(selected.displayModel,previewRoot.transform);model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.Euler(0,15,0);
            foreach(var t in model.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
            var renderers=model.GetComponentsInChildren<Renderer>();var bounds=new Bounds(model.transform.position,Vector3.one);
            if(renderers.Length>0){bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);}
            var cameraObject=new GameObject("Portrait camera",typeof(Camera));cameraObject.transform.SetParent(previewRoot.transform);
            var cam=cameraObject.GetComponent<Camera>();cam.cullingMask=1<<31;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Hex("101E2C");cam.orthographic=true;cam.orthographicSize=bounds.extents.y*1.16f;cam.nearClipPlane=.05f;cam.farClipPlane=20;
            cameraObject.transform.position=bounds.center+new Vector3(0,0,4);cameraObject.transform.LookAt(bounds.center);
            var lightObject=new GameObject("Portrait light",typeof(Light));lightObject.transform.SetParent(previewRoot.transform);lightObject.transform.rotation=Quaternion.Euler(35,-130,0);
            lightObject.transform.position=bounds.center+new Vector3(0,1,2);
            var light=lightObject.GetComponent<Light>();light.type=LightType.Point;light.range=6;light.cullingMask=1<<31;light.intensity=8;
            previewTexture=new RenderTexture(600,600,24);previewTexture.Create();cam.targetTexture=previewTexture;avatarView.texture=previewTexture;
            avatarLabel.text="OPERADOR "+(data.GetSelectedCharacterIndex+1).ToString("00")+" / "+selected.characterName;avatarLabel.richText=false;
        }
        void ClearPreview(){if(previewRoot!=null)Destroy(previewRoot);if(previewTexture!=null){previewTexture.Release();Destroy(previewTexture);}previewRoot=null;previewTexture=null;}
    }
}
