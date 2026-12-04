using System.Reflection;
using UnityEditor.Build.Profile;
var path = "Assets/Settings/Build Profiles/CyberDefenseCoop Web ItchIO.asset";
var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(path);
var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
var property = typeof(BuildProfile).GetProperty("playerSettings", flags);
if (property.GetValue(profile) == null)
    typeof(BuildProfile).GetMethod("CreatePlayerSettingsFromGlobal", flags).Invoke(profile, null);
var settings = (PlayerSettings)property.GetValue(profile);
var so = new SerializedObject(settings);
void Integer(string name, int value) { var p = so.FindProperty(name); if(p == null) throw new Exception(name); p.intValue = value; }
void Boolean(string name, bool value) { var p = so.FindProperty(name); if(p == null) throw new Exception(name); p.boolValue = value; }
void String(string name, string value) { var p = so.FindProperty(name); if(p == null) throw new Exception(name); p.stringValue = value; }
Integer("webGLCompressionFormat", (int)WebGLCompressionFormat.Gzip);
Boolean("webGLDecompressionFallback", true);
Boolean("webGLDataCaching", true);
Integer("webGLInitialMemorySize", 256);
Integer("webGLMaximumMemorySize", 2048);
Integer("webGLMemoryGrowthMode", 2);
Boolean("webGLThreadsSupport", false);
String("webGLTemplate", "PROJECT:CyberDefenseItch");
String("productName", "CyberDefenseCoop");
Integer("defaultScreenWidth", 1280); Integer("defaultScreenHeight", 720);
Boolean("runInBackground", true);
so.ApplyModifiedPropertiesWithoutUndo();
var symbols = PlayerSettings.GetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.Standalone).Split(';').Where(x=>!string.IsNullOrWhiteSpace(x) && x!="ENABLE_RUNTIME_PIPELINE_DEV").ToArray();
profile.scriptingDefines = symbols;
var ps = new SerializedObject(profile);
var has = ps.FindProperty("m_HasScriptingDefines"); if(has!=null){has.boolValue=true;ps.ApplyModifiedPropertiesWithoutUndo();}
typeof(BuildProfile).GetMethod("SerializePlayerSettings", flags).Invoke(profile, null);
EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets();
BuildProfile.SetActiveBuildProfile(profile);
return new { profile = path, defines = symbols, template = "PROJECT:CyberDefenseItch", compression = "Gzip + fallback", memory = "256-2048 MB", scenes = profile.scenes.Select(x=>x.path).ToArray() };
