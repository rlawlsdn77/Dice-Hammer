using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// NotoSansKR을 TextMesh Pro 기본 폰트로 지정한다.
// 폰트 에셋이 아직 없으면 에디터가 켜질 때 한 번 자동으로 실행되고, 그 뒤에는 메뉴(Tools → Font)로만 다시 실행한다.
[InitializeOnLoad]
public static class DefaultFontSetup
{
    private const string FontPath = "Assets/Fonts/NotoSansKR-Regular.otf";
    private const string FontAssetPath = "Assets/Fonts/NotoSansKR-Regular SDF.asset";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

    // [InitializeOnLoad] 때문에 에디터가 켜질 때(스크립트를 다시 컴파일할 때도) 불린다.
    // 에셋을 바로 만들면 아직 준비가 안 됐을 수 있어서, 에디터가 한숨 돌린 뒤(delayCall) 확인한다.
    static DefaultFontSetup()
    {
        EditorApplication.delayCall += ApplyIfFontAssetMissing;
    }

    private static void ApplyIfFontAssetMissing()
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (fontAsset == null)
            Apply();
    }

    [MenuItem("Tools/Font/Set NotoSansKR as Default Font")]
    private static void Apply()
    {
        TMP_Settings settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath);
        if (settings == null)
        {
            Debug.LogWarning("[DefaultFontSetup] TMP Settings를 찾을 수 없습니다: " + TmpSettingsPath);
            return;
        }

        // 폰트 에셋이 있으면 그걸 쓰고, 없으면 새로 만든다
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (fontAsset == null)
            fontAsset = CreateFontAsset();

        if (fontAsset == null)
            return;

        // TMP Settings의 기본 폰트 칸에 넣는다 (private 필드라 SerializedObject로 접근)
        SerializedObject serializedSettings = new SerializedObject(settings);
        serializedSettings.FindProperty("m_defaultFontAsset").objectReferenceValue = fontAsset;
        serializedSettings.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();

        Debug.Log("[DefaultFontSetup] TMP 기본 폰트를 " + fontAsset.name + "(으)로 지정했습니다.");
    }

    private static TMP_FontAsset CreateFontAsset()
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null)
        {
            Debug.LogWarning("[DefaultFontSetup] 폰트 파일을 찾을 수 없습니다: " + FontPath);
            return null;
        }

        // 한글은 글자 수가 많아서 Dynamic(쓰는 글자만 그때그때 아틀라스에 추가) + 아틀라스 여러 장으로 만든다
        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        fontAsset.name = "NotoSansKR-Regular SDF";

        AssetDatabase.CreateAsset(fontAsset, FontAssetPath);

        // 아틀라스 텍스처와 머티리얼을 폰트 에셋 안에 같이 저장한다
        fontAsset.atlasTexture.name = fontAsset.name + " Atlas";
        AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);

        fontAsset.material.name = fontAsset.name + " Material";
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        return fontAsset;
    }
}
