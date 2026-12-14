using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class LumenSetup {
 [MenuItem("DreamJumb/Create Game Scene")] public static void Setup(){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);new GameObject("DreamJumb Game").AddComponent<LumenGame>();System.IO.Directory.CreateDirectory("Assets/Scenes");EditorSceneManager.SaveScene(scene,"Assets/Scenes/Lumen.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Lumen.unity",true)};PlayerSettings.productName="DreamJumb";PlayerSettings.companyName="Banh Games";PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;AssetDatabase.SaveAssets();}
}


