using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class LumenGame {
 static LumenGame instance;
 static readonly string[] PageScenes = {
  "Home", "Maps", "Stages", "Characters", "Settings", "Controls", "Pause", "Result"
 };
 Scene presentationScene;
 Scene gameplayScene;
 bool loadingPresentation;
 string requestedPresentation;

 public static string PageScenePath(int page) => "Assets/Scenes/UI/" + PageScenes[page] + ".unity";
 public static string StageScenePath(int number) => $"Assets/Scenes/Stages/Stage_{number:00}.unity";
 public static int PageSceneCount => PageScenes.Length;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
 static void ResetSceneBootstrap() => instance = null;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void BootstrapScene() {
  if (!instance) new GameObject("DreamJumb Session").AddComponent<LumenGame>();
 }

 int ConfigureSceneEntry(Scene scene) {
  for (int i = 0; i < PageScenes.Length; i++) {
   if (scene.path != PageScenePath(i)) continue;
   menuPage = (MenuPage)i;
   paused = menuPage == MenuPage.Pause;
   started = paused;
   return 1;
  }
  for (int i = 1; i <= MapCatalog.All.Length; i++) {
   if (scene.path != StageScenePath(i)) continue;
   started = true;
   return i;
  }
  return 1;
 }

 string DesiredScenePath() => started && !paused && !lost && !won
  ? StageScenePath(stage) : PageScenePath((int)menuPage);

 void SyncPresentation() {
  string path = DesiredScenePath();
  if (loadingPresentation || requestedPresentation == path) return;
  requestedPresentation = path;
  loadingPresentation = true;
  StartCoroutine(LoadPresentation(path));
 }

 IEnumerator LoadPresentation(string path) {
  // Keep the paused world resident while the pause, settings or result scene is active.
  string worldPath = started ? StageScenePath(stage) : null;
  if (worldPath != null && worldPath != path) {
   var world = SceneManager.GetSceneByPath(worldPath);
   int worldIndex = SceneUtility.GetBuildIndexByScenePath(worldPath);
   if (!world.isLoaded && worldIndex >= 0)
    yield return SceneManager.LoadSceneAsync(worldIndex, LoadSceneMode.Additive);
  }
  var next = SceneManager.GetSceneByPath(path);
  int sceneIndex = SceneUtility.GetBuildIndexByScenePath(path);
  if (!next.isLoaded && sceneIndex >= 0) {
   yield return SceneManager.LoadSceneAsync(sceneIndex, LoadSceneMode.Additive);
   next = SceneManager.GetSceneByPath(path);
  }
  if (!next.isLoaded) {
   Debug.LogError($"DreamJumb scene missing from Build Profiles: {path}");
   loadingPresentation = false;
   yield break;
  }

  var previousPresentation = presentationScene;
  var previousWorld = gameplayScene;
  gameplayScene = worldPath == null ? default : SceneManager.GetSceneByPath(worldPath);
  presentationScene = next;
  SceneManager.SetActiveScene(next);

  // Level is a scene-owned root. Move it before unloading any prior scene.
  var owner = gameplayScene.isLoaded ? gameplayScene : next;
  if (level && level.scene != owner) SceneManager.MoveGameObjectToScene(level, owner);

  if (previousPresentation.isLoaded && previousPresentation != next && previousPresentation != gameplayScene)
   yield return SceneManager.UnloadSceneAsync(previousPresentation);
  if (previousWorld != previousPresentation && previousWorld.isLoaded && previousWorld != next && previousWorld != gameplayScene)
   yield return SceneManager.UnloadSceneAsync(previousWorld);
  loadingPresentation = false;
 }
}
