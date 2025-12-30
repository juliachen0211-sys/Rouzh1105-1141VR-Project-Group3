// Assets/Scripts/TransformData.cs
using System;
using UnityEngine;

[Serializable]
public class TransformData
{
    public string name;
    public Vector3 localPosition;
    public Vector3 localRotation; // Euler angles
    public Vector3 localScale = Vector3.one;

    public TransformData parent; // 引用父节点（用于重建层级）
    public TransformData[] children; // 子节点数组

    // 构造函数：从 Transform 创建数据
    public TransformData(Transform t)
    {
        name = t.name;
        localPosition = t.localPosition;
        localRotation = t.localEulerAngles;
        localScale = t.localScale;
        children = new TransformData[t.childCount];
        
        for (int i = 0; i < t.childCount; i++)
        {
            children[i] = new TransformData(t.GetChild(i));
            children[i].parent = this; // 设置父引用
        }
    }

    // 从数据重建 GameObject
    public GameObject Instantiate(Transform parent = null)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localRotation = Quaternion.Euler(localRotation);
        go.transform.localScale = localScale;

        foreach (var childData in children)
        {
            childData.Instantiate(go.transform);
        }

        return go;
    }
}