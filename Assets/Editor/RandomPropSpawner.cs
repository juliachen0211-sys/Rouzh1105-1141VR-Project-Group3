using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public class RandomPropSpawner : EditorWindow
{
    private Transform parent;
    private List<Object> prefabList = new List<Object>();
    private int spawnCount = 10;
    private float minZ = 1f;
    private float maxZ = 1000f;
    private float minDistance = 2f; // 避免重疊的最小距離

    private readonly float[] allowedX = { -1.8f, 0f, 1.8f };

    [MenuItem("Tools/Spawn Random Props")]
    public static void ShowWindow()
    {
        GetWindow<RandomPropSpawner>("Prop Spawner");
    }

    private void OnGUI()
    {
        GUILayout.Label("Random Prop Spawner", EditorStyles.boldLabel);

        parent = (Transform)EditorGUILayout.ObjectField("Parent (Optional)", parent, typeof(Transform), true);

        EditorGUILayout.Space();

        spawnCount = EditorGUILayout.IntField("Spawn Count", spawnCount);
        minZ = EditorGUILayout.FloatField("Min Z", minZ);
        maxZ = EditorGUILayout.FloatField("Max Z", maxZ);
        minDistance = EditorGUILayout.FloatField("Min Distance (Avoid Overlap)", minDistance);

        EditorGUILayout.Space();

        GUILayout.Label("Prefabs (Drag & Drop):", EditorStyles.boldLabel);

        // 支援多選 Prefab
        var newPrefabList = new List<Object>(prefabList);
        for (int i = 0; i < newPrefabList.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            newPrefabList[i] = EditorGUILayout.ObjectField(newPrefabList[i], typeof(GameObject), false);
            if (GUILayout.Button("X", GUILayout.Width(20)))
            {
                newPrefabList.RemoveAt(i);
                i--;
            }
            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("+ Add Prefab"))
        {
            newPrefabList.Add(null);
        }

        prefabList = newPrefabList;

        EditorGUILayout.Space();

        if (GUILayout.Button("Spawn Props", GUILayout.Height(40)))
        {
            SpawnProps();
        }
    }

    private void SpawnProps()
    {
        if (spawnCount <= 0)
        {
            Debug.LogWarning("Spawn count must be greater than 0.");
            return;
        }

        var validPrefabs = prefabList
            .Where(p => p != null && p is GameObject)
            .Select(p => p as GameObject)
            .ToList();

        if (validPrefabs.Count == 0)
        {
            Debug.LogError("No valid Prefabs assigned!");
            return;
        }

        List<Vector3> usedPositions = new List<Vector3>();

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 position = GetValidRandomPosition(usedPositions);
            if (position == Vector3.zero && usedPositions.Count > 0) break; // 無法找到位置

            GameObject randomPrefab = validPrefabs[Random.Range(0, validPrefabs.Count)];
            GameObject instance = PrefabUtility.InstantiatePrefab(randomPrefab) as GameObject;

            if (instance == null)
            {
                Debug.LogError($"Failed to instantiate {randomPrefab.name}");
                continue;
            }

            instance.transform.position = position;
            instance.transform.SetParent(parent, false); // worldPositionStays = false

            usedPositions.Add(position);
        }

        Debug.Log($"Spawned {usedPositions.Count} props.");
    }

    private Vector3 GetValidRandomPosition(List<Vector3> usedPositions)
    {
        int maxAttempts = 100;
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float x = allowedX[Random.Range(0, allowedX.Length)];
            float z = Random.Range(minZ, maxZ);
            Vector3 candidate = new Vector3(x, 0f, z);

            bool tooClose = false;
            foreach (var pos in usedPositions)
            {
                if (Vector3.Distance(candidate, pos) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
            {
                return candidate;
            }
        }

        Debug.LogWarning("Could not find a non-overlapping position after 100 attempts.");
        return Vector3.zero; // 表示失敗
    }
}