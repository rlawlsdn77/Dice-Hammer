using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// 편집 중에 미리 만들어 둔 오브젝트 묶음 (프리팹 사본을 꺼진 자식으로 둠).
// 플레이 중에는 새로 만들지 않고 꺼진 것을 꺼내 쓴다 → Instantiate · Destroy가 없어서 화면이 멈칫하지 않는다.
// 개수는 쓰는 쪽이 SO 값으로 Bake(개수)를 불러 맞춘다 (IBakeable).
public class PrebakedPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private List<GameObject> items = new List<GameObject>();   // 미리 만든 사본 (편집 중에 채움)

    private bool hasWarnedEmpty;

    public IReadOnlyList<GameObject> Items => items;
    public GameObject Prefab => prefab;

    // 꺼져 있는 것 하나 (켜지는 않음 — 켜기 전에 위치 등을 정하도록). 다 쓰고 있으면 null (경고는 한 번만)
    public GameObject Get()
    {
        foreach (GameObject item in items)
        {
            if (item.activeSelf == false)
                return item;
        }

        if (hasWarnedEmpty == false)
        {
            hasWarnedEmpty = true;
            Debug.LogWarning("[PrebakedPool] " + name + "에 남은 것이 없습니다 (" + items.Count + "개 모두 사용 중). 미리 만들어 둘 개수를 늘리세요.");
        }
        return null;
    }

    public void HideAll()
    {
        foreach (GameObject item in items)
            item.SetActive(false);
    }

#if UNITY_EDITOR
    // 자식을 count개로 맞춘다: 모자라면 프리팹 사본을 꺼진 채로 만들고, 남으면 뒤에서부터 지운다
    public void Bake(int count)
    {
        if (items.RemoveAll(item => item == null) > 0)
            BakeUtility.Changed = true;

        while (items.Count < count)
        {
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, transform);
            item.name = prefab.name + "_" + items.Count.ToString("00");
            item.SetActive(false);
            Undo.RegisterCreatedObjectUndo(item, "Bake");
            BakeUtility.Record(this);
            items.Add(item);
            BakeUtility.Done(this);
        }

        while (items.Count > count)
        {
            GameObject last = items[items.Count - 1];
            BakeUtility.Record(this);
            items.RemoveAt(items.Count - 1);
            BakeUtility.Done(this);
            Undo.DestroyObjectImmediate(last);
        }
    }
#endif
}
