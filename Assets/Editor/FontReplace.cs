#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;

public class FontReplacerWindow : EditorWindow
{
    private Font newLegacyFont;
    private TMP_FontAsset newTMPFont;

    [MenuItem("Tools/Font Replacer")]
    private static void Open()
    {
        GetWindow<FontReplacerWindow>("Font Replacer");
    }

    private void OnGUI()
    {
        GUILayout.Label("1. 拖入新字体", EditorStyles.boldLabel);
        newLegacyFont = (Font)EditorGUILayout.ObjectField("Legacy Font (Text)", newLegacyFont, typeof(Font), false);
        newTMPFont = (TMP_FontAsset)EditorGUILayout.ObjectField("TMP Font (TextMeshPro)", newTMPFont, typeof(TMP_FontAsset), false);

        GUILayout.Space(10);
        if (GUILayout.Button("Replace Fonts in Scene", GUILayout.Height(30)))
        {
            ReplaceInScene();
        }
    }

    private void ReplaceInScene()
    {
        if (newLegacyFont == null && newTMPFont == null)
        {
            EditorUtility.DisplayDialog("提示", "至少指定一种字体！", "OK");
            return;
        }

        int countLegacy = 0, countTMP = 0;

        // Legacy Text
        foreach (var text in FindObjectsOfType<Text>(true))
        {
            Undo.RecordObject(text, "Replace Font");
            text.font = newLegacyFont;
            EditorUtility.SetDirty(text);
            countLegacy++;
        }

        // TextMeshProUGUI
        foreach (var tmp in FindObjectsOfType<TextMeshProUGUI>(true))
        {
            Undo.RecordObject(tmp, "Replace Font");
            tmp.font = newTMPFont;
            EditorUtility.SetDirty(tmp);
            countTMP++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("完成", $"替换完成！\nLegacy Text: {countLegacy}\nTextMeshProUGUI: {countTMP}", "OK");
    }
}
#endif