using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// SO 값을 프리팹 · 씬에 미리 적용한다 (IBakeable.Bake: 크기 · 위치 · 글자 · 미리 만들어 둘 오브젝트).
// 메뉴 Tools → Dice Hammer → Bake로 직접 돌리고, 플레이를 켜기 직전과 빌드 직전에도 저절로 돌린다.
// 값이 같으면 아무것도 바꾸지 않으므로 여러 번 돌려도 된다.
[InitializeOnLoad]
public class SceneBaker : IPreprocessBuildWithReport
{
    private const string PrefabFolder = "Assets/Prefabs";

    public int callbackOrder => 0;

    static SceneBaker()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    [MenuItem("Tools/Dice Hammer/Bake")]
    private static void BakeFromMenu()
    {
        if (BakeAll())
            Debug.Log("[SceneBaker] 바뀐 값을 적용했습니다. 씬을 저장하세요.");
        else
            Debug.Log("[SceneBaker] 바뀐 값이 없습니다.");
    }

    // 플레이를 켜기 직전 (편집 씬이 플레이 씬으로 복사되기 전)
    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode)
            return;

        if (BakeAll())
            Debug.Log("[SceneBaker] 플레이 전에 바뀐 값을 적용했습니다. 플레이를 끈 뒤 씬을 저장하세요.");
    }

    // 빌드 직전: 빌드에 들어가는 씬을 열어 굽고, 바뀌었으면 저장한다 (빌드는 저장된 씬 파일을 씀)
    public void OnPreprocessBuild(BuildReport report)
    {
        BakePrefabs();

        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (buildScene.enabled == false)
                continue;

            Scene scene = SceneManager.GetSceneByPath(buildScene.path);
            bool wasOpen = scene.isLoaded;
            if (wasOpen == false)
                scene = EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Additive);

            if (BakeScene(scene))
            {
                EditorSceneManager.SaveScene(scene);
                Debug.Log("[SceneBaker] 빌드 전에 바뀐 값을 적용하고 씬을 저장했습니다: " + buildScene.path);
            }

            if (wasOpen == false)
                EditorSceneManager.CloseScene(scene, true);
        }
    }

    // 프리팹을 먼저 굽고(씬의 사본이 그 값을 받음) 열린 씬을 굽는다. 하나라도 바뀌었으면 true
    private static bool BakeAll()
    {
        bool changed = BakePrefabs();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (BakeScene(SceneManager.GetSceneAt(i)))
                changed = true;
        }
        return changed;
    }

    // Prefabs 폴더의 프리팹을 하나씩 열어 굽고, 바뀌었으면 저장한다
    private static bool BakePrefabs()
    {
        bool changed = false;
        BakeUtility.UseUndo = false;

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = PrefabUtility.LoadPrefabContents(path);

            BakeUtility.Changed = false;
            foreach (IBakeable bakeable in root.GetComponentsInChildren<IBakeable>(true))
                bakeable.Bake();

            if (BakeUtility.Changed)
            {
                PrefabUtility.SaveAsPrefabAsset(root, path);
                Debug.Log("[SceneBaker] 프리팹에 바뀐 값을 적용하고 저장했습니다: " + path);
                changed = true;
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        BakeUtility.UseUndo = true;
        return changed;
    }

    // scene의 IBakeable을 모두 굽는다 (꺼진 오브젝트 포함). 바뀌었으면 씬을 '바뀜'으로 표시하고 true
    private static bool BakeScene(Scene scene)
    {
        if (scene.isLoaded == false)
            return false;

        // 굽는 중에 새로 만든 오브젝트(풀 사본)는 이미 프리팹 값을 받았으므로 처음 목록만 돈다
        List<IBakeable> bakeables = new List<IBakeable>();
        foreach (GameObject root in scene.GetRootGameObjects())
            bakeables.AddRange(root.GetComponentsInChildren<IBakeable>(true));

        BakeUtility.Changed = false;
        foreach (IBakeable bakeable in bakeables)
            bakeable.Bake();

        if (BakeUtility.Changed)
            EditorSceneManager.MarkSceneDirty(scene);
        return BakeUtility.Changed;
    }
}
