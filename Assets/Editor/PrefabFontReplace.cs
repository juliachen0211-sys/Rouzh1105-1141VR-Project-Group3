#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class PrefabFontReplacerWindow : EditorWindow
{
    private Font newLegacyFont;
    private TMP_FontAsset newTMPFont;
    private GameObject[] selection;

    [MenuItem("Tools/Prefab Font Replacer")]
    static void Open()
    {
        GetWindow<PrefabFontReplacerWindow>("Prefab Font Replacer");
    }

    private void OnGUI()
    {
        GUILayout.Label("1. 拖入新字体", EditorStyles.boldLabel);
        newLegacyFont = (Font)EditorGUILayout.ObjectField("Legacy Font (Text)", newLegacyFont, typeof(Font), false);
        newTMPFont    = (TMP_FontAsset)EditorGUILayout.ObjectField("TMP Font (TextMeshPro)", newTMPFont, typeof(TMP_FontAsset), false);

        GUILayout.Space(10);
        if (GUILayout.Button("Replace Fonts in Selected Prefabs", GUILayout.Height(30)))
        {
            // 获取 Project 视图里选中的预制体
            selection = Selection.objects.OfType<GameObject>().Where(go => PrefabUtility.IsPartOfPrefabAsset(go)).ToArray();
            if (selection.Length == 0)
            {
                EditorUtility.DisplayDialog("提示", "请在 Project 视图中先选中要处理的预制体！", "OK");
                return;
            }
            ReplaceInPrefabs();
        }
    }

    private void ReplaceInPrefabs()
    {
        int totalLegacy = 0, totalTMP = 0;

        foreach (GameObject prefabRoot in selection)
        {
            // 必须打开预制体资源才能修改并保存
            string path = AssetDatabase.GetAssetPath(prefabRoot);
            GameObject contentsRoot = PrefabUtility.LoadPrefabContents(path);

            // 1. Legacy Text
            foreach (var t in contentsRoot.GetComponentsInChildren<Text>(true))
            {
                Undo.RecordObject(t, "Replace Font");
                t.font = newLegacyFont;
                totalLegacy++;
            }

            // 2. TextMeshProUGUI
            foreach (var tmp in contentsRoot.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                Undo.RecordObject(tmp, "Replace TMP Font");
                tmp.font = newTMPFont;
                totalTMP++;
            }

            // 保存并关闭
            PrefabUtility.SaveAsPrefabAsset(contentsRoot, path);
            PrefabUtility.UnloadPrefabContents(contentsRoot);
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("完成", $"已保存到磁盘！\nLegacy Text: {totalLegacy}\nTextMeshProUGUI: {totalTMP}", "OK");
    }
}
#endif