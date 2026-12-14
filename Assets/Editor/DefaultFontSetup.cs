using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// NotoSansKR을 TextMesh Pro 기본 폰트로 지정한다.
// 폰트 에셋이 아직 없으면 에디터가 켜질 때 한 번 자동으로 실행되고, 그 뒤에는 메뉴(Tools → Font)로만 다시 실행한다.
// 폰트 에셋은 Static(쓰는 글자만 미리 넣어 둠)이라, 코드 · 씬 · 데이터(SO)에 새 글자를 쓰면 메뉴 Tools → Font → Fill Atlas로 다시 채운다.
// 빌드할 때는 FontAtlasBuildStep이 빠진 글자가 있는지 보고 저절로 다시 채운다.
[InitializeOnLoad]
public static class DefaultFontSetup
{
    private const string FontPath = "Assets/Fonts/NotoSansKR-Regular.otf";
    private const string FontAssetPath = "Assets/Fonts/NotoSansKR-Regular SDF.asset";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private const string DataFolder = "Assets/Data";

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

    // 쓰는 글자(ASCII + 코드의 "문자열" + 데이터(SO)의 글자 칸 + 열린 씬의 TMP 글자)만 아틀라스에 다시 채우고 Static으로 둔다.
    // Static이라 플레이해도 폰트 파일이 안 바뀐다. 대신 새 글자를 쓰면 이 메뉴를 다시 실행해야 □로 안 나온다
    [MenuItem("Tools/Font/Fill Atlas with Used Characters (Static)")]
    private static void FillStaticAtlas()
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        string characters = CollectUsedCharacters();

        // 글자를 넣으려면 잠깐 Dynamic이어야 한다
        fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        fontAsset.ClearFontAssetData(true);
        string missingCharacters;
        fontAsset.TryAddCharacters(characters, out missingCharacters);
        fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;

        // 빌드할 때 아틀라스를 비우지 않게 (private 필드라 SerializedObject로 접근)
        SerializedObject serializedFont = new SerializedObject(fontAsset);
        serializedFont.FindProperty("m_ClearDynamicDataOnBuild").boolValue = false;
        serializedFont.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();

        Debug.Log("[DefaultFontSetup] 아틀라스에 글자 " + characters.Length + "개를 넣었습니다 (Static).");
        if (missingCharacters.Length > 0)
            Debug.LogWarning("[DefaultFontSetup] 폰트에 없는 글자: " + missingCharacters);
    }

    // 빌드 직전에 부른다 (FontAtlasBuildStep): 쓰는 글자 중 아틀라스에 없고 폰트에는 있는 글자가 있으면 아틀라스를 다시 채운다.
    // 새로 넣은 글자를 돌려준다 (없으면 "" = 폰트 파일을 건드리지 않음)
    public static string FillAtlasIfNeeded()
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        FontEngine.LoadFontFace(font);

        string newCharacters = "";
        foreach (char c in CollectUsedCharacters())
        {
            if (fontAsset.characterLookupTable.ContainsKey(c))
                continue;

            // 폰트에 아예 없는 글자는 다시 채워도 안 들어가므로 뺀다 (매 빌드마다 다시 채우지 않게)
            uint glyphIndex;
            if (FontEngine.TryGetGlyphIndex(c, out glyphIndex) && glyphIndex != 0)
                newCharacters += c;
        }

        if (newCharacters.Length > 0)
            FillStaticAtlas();
        return newCharacters;
    }

    private static string CollectUsedCharacters()
    {
        // ASCII (영문 · 숫자 · 기호 · 리치 텍스트 태그)
        string characters = "";
        for (char c = ' '; c <= '~'; c++)
            characters += c;

        // 코드의 "문자열" 안 글자 (주석은 안 넣음)
        foreach (string path in Directory.GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories))
        {
            foreach (Match match in Regex.Matches(File.ReadAllText(path), "\"[^\"\\n]*\""))
                characters = AddNewCharacters(characters, match.Value);
        }

        // 데이터(Assets/Data의 SO)의 글자 칸 (배열 · 묶음 안 칸 포함)
        foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { DataFolder }))
        {
            ScriptableObject data = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(guid));
            SerializedProperty property = new SerializedObject(data).GetIterator();
            while (property.Next(true))
            {
                if (property.propertyType == SerializedPropertyType.String)
                    characters = AddNewCharacters(characters, property.stringValue);
            }
        }

        // 열린 씬의 글자 (꺼진 오브젝트 포함)
        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            characters = AddNewCharacters(characters, text.text);

        return characters;
    }

    // text의 글자 중 characters에 아직 없는 것을 뒤에 붙인다 (줄바꿈 같은 제어 문자는 뺌)
    private static string AddNewCharacters(string characters, string text)
    {
        foreach (char c in text)
        {
            if (c >= ' ' && characters.IndexOf(c) < 0)
                characters += c;
        }
        return characters;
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
