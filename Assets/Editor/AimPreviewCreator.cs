using UnityEditor;
using UnityEngine;

/// <summary>
/// Hierarchy 우클릭 → Dice Hammer → Aim Preview 로 공격 범위 부채꼴 Quad를 만든다.
/// Quad 생성, 콜라이더 제거, 머티리얼(없으면 생성) 연결, AimPreview 추가, Player 연결까지 한 번에.
/// </summary>
static class AimPreviewCreator
{
    const string ShaderName = "DiceHammer/AimFan";
    const string MaterialFolder = "Assets/Assets/Material";
    const string MaterialPath = MaterialFolder + "/Mat_AimFan.mat";

    [MenuItem("GameObject/Dice Hammer/Aim Preview (공격 범위)", false, 10)]
    static void Create(MenuCommand command)
    {
        var material = LoadOrCreateMaterial();
        if (material == null)
            return;

        var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = "AimPreview";
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial = material;

        var preview = go.AddComponent<AimPreview>();
        var so = new SerializedObject(preview);
        so.FindProperty("player").objectReferenceValue = Object.FindFirstObjectByType<PlayerController>();
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObjectUtility.SetParentAndAlign(go, command.context as GameObject);
        Undo.RegisterCreatedObjectUndo(go, "Create Aim Preview");
        Selection.activeObject = go;
    }

    static Material LoadOrCreateMaterial()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material != null)
            return material;

        var shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            Debug.LogError($"[AimPreviewCreator] 셰이더를 찾을 수 없습니다: {ShaderName}");
            return null;
        }

        string path = AssetDatabase.IsValidFolder(MaterialFolder) ? MaterialPath : "Assets/Mat_AimFan.mat";
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
        return material;
    }
}
