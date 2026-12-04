using UnityEngine.Rendering.Universal;
var folder = "Assets/Resources/WebSupport";
if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Resources", "WebSupport");
var output = folder + "/WebRenderPipeline.asset";
if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(output) == null)
    AssetDatabase.CopyAsset("Assets/Settings/PC_RPAsset.asset", output);
var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(output);
var serialized = new SerializedObject(pipeline);
serialized.FindProperty("m_MainLightShadowmapResolution").intValue=1024;
serialized.FindProperty("m_AdditionalLightsShadowmapResolution").intValue=1024;
serialized.FindProperty("m_ShadowCascadeCount").intValue=2;
serialized.FindProperty("m_ShadowDistance").floatValue=40f;
serialized.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(pipeline);
var scenes = new[]{"Assets/Clean Multiplayer Pro/Scenes/Menu.unity","Assets/Clean Multiplayer Pro/Scenes/Game.unity","Assets/Clean Multiplayer Pro/Scenes/Environment 1.unity"};
var dependencies = AssetDatabase.GetDependencies(scenes, true);
var changed = new List<string>();
var audio = new List<object>();
var textures = new List<object>();
foreach(var path in dependencies) {
    var importer=AssetImporter.GetAtPath(path);
    if(importer is TextureImporter texture) {
        int width, height; try { texture.GetSourceTextureWidthAndHeight(out width, out height); } catch (InvalidOperationException) { continue; }
        if((texture.textureType==TextureImporterType.Default || texture.textureType==TextureImporterType.NormalMap) && Math.Max(width,height)>2048 && !(texture.textureType==TextureImporterType.Default && (path.EndsWith(".exr") || path.EndsWith(".hdr")))) {
            var web=texture.GetPlatformTextureSettings("WebGL");
            web.overridden=true;web.maxTextureSize=2048;web.format=TextureImporterFormat.DXT5Crunched;web.crunchedCompression=true;web.compressionQuality=70;
            texture.SetPlatformTextureSettings(web);texture.SaveAndReimport();changed.Add(path);
        }
        textures.Add(new { path, width, height });
    }
    if(importer is AudioImporter clip) {
        audio.Add(new { path, originalBytes=new System.IO.FileInfo(path).Length, loadType=clip.defaultSampleSettings.loadType.ToString(), quality=clip.defaultSampleSettings.quality });
    }
}
AssetDatabase.SaveAssets();
var audit=new { scenes, dependencyCount=dependencies.Length, webTextureOverrides=changed, audio, textures, urp="Shadow atlas 1024, 2 cascades, distance 40; other PC settings retained" };
System.IO.File.WriteAllText("Temp/WebGLAssetAudit.json",Newtonsoft.Json.JsonConvert.SerializeObject(audit,Newtonsoft.Json.Formatting.Indented));
return new { dependencies=dependencies.Length, changedTextures=changed, audioClips=audio.Count };
