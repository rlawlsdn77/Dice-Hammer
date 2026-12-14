#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// IBakeable.Bake에서 쓰는 도구. 값이 다를 때만 바꾸고(Undo에 남김) Changed를 켠다.
// 같은 값이면 아무것도 안 해서, 플레이를 켤 때마다 씬이 '바뀜'으로 뜨지 않는다.
public static class BakeUtility
{
    // 이번 베이크에서 하나라도 바뀌었는지 (SceneBaker가 보고 저장할지 정함)
    public static bool Changed;

    // 씬 오브젝트면 true (되돌리기에 남김). 프리팹 파일을 열어 구울 때는 false
    public static bool UseUndo = true;

    public static void SetLocalPosition(Transform target, Vector3 value)
    {
        if (target.localPosition == value)
            return;
        Record(target);
        target.localPosition = value;
        Done(target);
    }

    public static void SetLocalScale(Transform target, Vector3 value)
    {
        if (target.localScale == value)
            return;
        Record(target);
        target.localScale = value;
        Done(target);
    }

    public static void SetRotation(Transform target, Quaternion value)
    {
        if (Quaternion.Angle(target.rotation, value) < 0.01f)
            return;
        Record(target);
        target.rotation = value;
        Done(target);
    }

    public static void SetText(TMP_Text target, string value)
    {
        if (target.text == value)
            return;
        Record(target);
        target.text = value;
        Done(target);
    }

    public static void SetColor(Graphic target, Color value)
    {
        if (target.color == value)
            return;
        Record(target);
        target.color = value;
        Done(target);
    }

    public static void SetSprite(Image target, Sprite value)
    {
        if (target.sprite == value)
            return;
        Record(target);
        target.sprite = value;
        Done(target);
    }

    public static void SetOrthographicSize(Camera target, float value)
    {
        if (target.orthographic && Mathf.Approximately(target.orthographicSize, value))
            return;
        Record(target);
        target.orthographic = true;
        target.orthographicSize = value;
        Done(target);
    }

    // 컴포넌트의 칸(연결 · 배열)을 바꾸기 전 · 후에 부른다 (값 비교는 부르는 쪽이 함)
    public static void Record(Object target)
    {
        if (UseUndo)
            Undo.RecordObject(target, "Bake");
    }

    public static void Done(Object target)
    {
        if (PrefabUtility.IsPartOfPrefabInstance(target))
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        EditorUtility.SetDirty(target);
        Changed = true;
    }
}
#endif
