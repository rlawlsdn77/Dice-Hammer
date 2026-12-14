using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 빌드 직전: 코드 · 데이터 · 빌드 씬에서 쓰는 글자 중 폰트 아틀라스(Static)에 빠진 글자가 있으면 다시 채운다.
// 빠진 글자가 없으면 폰트 파일을 건드리지 않는다. 채웠으면 폰트 에셋이 바뀌므로 다음 커밋에 넣으라고 알린다.
public class FontAtlasBuildStep : IPreprocessBuildWithReport
{
    // SceneBaker(0)가 씬 글자를 다 넣은 뒤에
    public int callbackOrder => 10;

    public void OnPreprocessBuild(BuildReport report)
    {
        // 씬 글자를 모으려면 빌드 씬이 열려 있어야 한다
        List<Scene> openedScenes = new List<Scene>();
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (buildScene.enabled == false || SceneManager.GetSceneByPath(buildScene.path).isLoaded)
                continue;
            openedScenes.Add(EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Additive));
        }

        string newCharacters = DefaultFontSetup.FillAtlasIfNeeded();

        foreach (Scene scene in openedScenes)
            EditorSceneManager.CloseScene(scene, true);

        if (newCharacters.Length > 0)
            Debug.LogWarning("[FontAtlasBuildStep] 아틀라스에 빠진 글자 " + newCharacters.Length + "개를 채웠습니다: " + newCharacters
                + "\n폰트 에셋(Assets/Fonts/NotoSansKR-Regular SDF.asset)이 바뀌었으니 다음 커밋에 넣으세요.");
    }
}
