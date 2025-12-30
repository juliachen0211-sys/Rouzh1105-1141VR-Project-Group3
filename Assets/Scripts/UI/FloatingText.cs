using UnityEngine;
using TMPro;   

[RequireComponent(typeof(TextMeshProUGUI))]
public class FloatingText : MonoBehaviour
{
    [Header("运动参数")]
    [SerializeField] private float floatSpeed   = 60f;   // 每秒上升多少像素
    [SerializeField] private float holdTime     = 0.5f; // 到顶点后停留多久
    [SerializeField] private float fadeTime     = 0.6f; // 淡出耗时

    [Header("顶点偏移")]
    [SerializeField] private float floatHeight  = 120f; // 相对起点再飘多高

    private TextMeshProUGUI txt;
    private RectTransform rectTrans;

    private Vector2 startPos;
    private float   elapsed;
    private Color   originalColor;

    private void Awake()
    {
        txt       = GetComponent<TextMeshProUGUI>();
        rectTrans = GetComponent<RectTransform>();
        originalColor = txt.color;
    }

    /// <summary>
    /// 外部调用：弹出一段文字
    /// </summary>
    /// <param name="content">文字内容</param>
    /// <param name="color">颜色（可空，空则保持原来的）</param>
    /// <param name="size">字号（可空，<=0 则保持原来的）</param>
    public void Play(string content, Color? color = null, float size = 40)
    {
        StopAllCoroutines();
        gameObject.SetActive(true);
        txt.text = content;
        if (color.HasValue) txt.color = color.Value;
        if (size  > 0)      txt.fontSize = size;

        startPos = new Vector2(0, 72f);
        elapsed   = 0f;
        CancelInvoke();
        Invoke(nameof(Recycle), holdTime + fadeTime); // 保险：万一协程没关
        StartCoroutine(Floating());
    }

    private System.Collections.IEnumerator Floating()
    {
        Vector2 targetPos = startPos + Vector2.up * floatHeight;

        // 1. 上升阶段
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * (floatSpeed / floatHeight);
            rectTrans.anchoredPosition = Vector2.Lerp(startPos, targetPos, elapsed);
            yield return null;
        }

        // 2. 停留阶段
        yield return new WaitForSeconds(holdTime);

        // 3. 淡出阶段
        float fadeElapsed = 0f;
        Color c = txt.color;
        while (fadeElapsed < fadeTime)
        {
            fadeElapsed += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, fadeElapsed / fadeTime);
            txt.color = c;
            yield return null;
        }

        Recycle();
    }

    /// <summary>
    /// 回收：隐藏 + 复位，等下次再用
    /// </summary>
    private void Recycle()
    {
        gameObject.SetActive(false);
        rectTrans.anchoredPosition = startPos;
        txt.color = originalColor;
    }
}