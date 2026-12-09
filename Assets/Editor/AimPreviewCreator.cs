using UnityEditor;
using UnityEngine;

// Hierarchy 우클릭 → Dice Hammer → Aim Preview 로 공격 범위 부채꼴 Quad를 만든다.
// Quad 생성, 콜라이더 제거, 머티리얼(없으면 생성) 연결, AimPreview 추가, Player 연결까지 한 번에.
public static class AimPreviewCreator
{
    private const string ShaderName = "DiceHammer/AimFan";
    private const string MaterialFolder = "Assets/Art/Material";
    private const string MaterialPath = "Assets/Art/Material/Mat_AimFan.mat";

    [MenuItem("GameObject/Dice Hammer/Aim Preview (공격 범위)", false, 10)]
    private static void Create(MenuCommand command)
    {
        Material material = LoadOrCreateMaterial();
        if (material == null)
            return;

        // 바닥에 깔 Quad. 클릭 판정이 필요 없으니 콜라이더는 지운다
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "AimPreview";
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        quad.GetComponent<MeshRenderer>().sharedMaterial = material;

        // AimPreview의 player 칸(private 필드)에 씬의 PlayerController를 넣는다
        AimPreview preview = quad.AddComponent<AimPreview>();
        SerializedObject serializedPreview = new SerializedObject(preview);
        serializedPreview.FindProperty("player").objectReferenceValue = Object.FindFirstObjectByType<PlayerController>();
        serializedPreview.ApplyModifiedPropertiesWithoutUndo();

        // 우클릭한 오브젝트의 자식으로 넣고, Ctrl+Z로 되돌릴 수 있게 등록
        GameObject parent = command.context as GameObject;
        GameObjectUtility.SetParentAndAlign(quad, parent);
        Undo.RegisterCreatedObjectUndo(quad, "Create Aim Preview");
        Selection.activeObject = quad;
    }

    // Mat_AimFan이 있으면 불러오고, 없으면 AimFan 셰이더로 새로 만든다
    private static Material LoadOrCreateMaterial()
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material != null)
            return material;

        Shader shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            Debug.LogError("[AimPreviewCreator] 셰이더를 찾을 수 없습니다: " + ShaderName);
            return null;
        }

        // 머티리얼 폴더가 없으면 Assets 바로 아래에 만든다
        string path = MaterialPath;
        if (AssetDatabase.IsValidFolder(MaterialFolder) == false)
            path = "Assets/Mat_AimFan.mat";

        material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
        return material;
    }
}
