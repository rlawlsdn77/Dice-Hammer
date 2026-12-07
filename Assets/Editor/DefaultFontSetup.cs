using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// NotoSansKR을 TextMesh Pro 기본 폰트로 지정한다.
/// 폰트 에셋이 아직 없으면 에디터 로드 시 한 번 자동 실행되고, 이후엔 메뉴로만 다시 실행한다.
/// </summary>
[InitializeOnLoad]
static class DefaultFontSetup
{
    const string FontPath = "Assets/Fonts/NotoSansKR-Regular.otf";
    const string FontAssetPath = "Assets/Fonts/NotoSansKR-Regular SDF.asset";
    const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

    static DefaultFontSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath) == null)
                Apply();
        };
    }

    [MenuItem("Tools/Font/Set NotoSansKR as Default Font")]
    static void Apply()
    {
        var settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath);
        if (settings == null)
        {
            Debug.LogWarning($"[DefaultFontSetup] TMP Settings를 찾을 수 없습니다: {TmpSettingsPath}");
            return;
        }

        var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath) ?? CreateFontAsset();
        if (fontAsset == null) return;

        var so = new SerializedObject(settings);
        so.FindProperty("m_defaultFontAsset").objectReferenceValue = fontAsset;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();

        Debug.Log($"[DefaultFontSetup] TMP 기본 폰트를 {fontAsset.name}(으)로 지정했습니다.");
    }

    static TMP_FontAsset CreateFontAsset()
    {
        var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null)
        {
            Debug.LogWarning($"[DefaultFontSetup] 폰트 파일을 찾을 수 없습니다: {FontPath}");
            return null;
        }

        // 한글은 글리프 수가 많아 Dynamic + 멀티 아틀라스로 필요한 글자만 채운다.
        var fontAsset = TMP_FontAsset.CreateFontAsset(
            font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        fontAsset.name = "NotoSansKR-Regular SDF";

        AssetDatabase.CreateAsset(fontAsset, FontAssetPath);

        fontAsset.atlasTexture.name = fontAsset.name + " Atlas";
        AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);

        fontAsset.material.name = fontAsset.name + " Material";
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        return fontAsset;
    }
}
