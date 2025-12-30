using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour 
{
    #region Public Fields
    [Header("跟隨目標設置")]
    public Transform target;     // 要跟隨的目標物體
    
    [Header("相機角度設置")]
    public float angle = 20;     // 相機傾斜角度
    
    [Header("相機位置設置")]
    public float distance = -5f; // 相機與目標的距離
    public float height = 2.5f;  // 相機相對於目標的高度
    #endregion

    #region Private Fields
    // 私有變量
    private Vector3 posCamera;   // 相機的目標位置
    private Vector3 angleCam;    // 相機的目標角度
    private bool shake;          // 是否正在震動
    
    // 單例實例
    public static CameraFollow instace;
    #endregion

    /// <summary>
    /// 初始化相機跟隨組件
    /// </summary>
    void Start()
    {
        // 設置單例實例
        instace = this;
        Debug.Log($"[CameraFollow] 相機跟隨系統初始化完成 - 角度: {angle}, 距離: {distance}, 高度: {height}");
    }

    // /// <summary>
    // /// 固定更新，在物理計算之前調用
    // /// 確保相機不會低於最小高度
    // /// </summary>
    // private void FixedUpdate()
    // {
    //     // // 如果相機位置過低，則將其提升到最低高度
    //     // if (transform.position.y < 0f)
    //     // {
    //     //     Vector3 oldPosition = transform.position;
    //     //     transform.position = new Vector3(transform.position.x, 2f, transform.position.z);
    //     // }
    // }

    /// <summary>
    /// 延遲更新，在所有Update方法之後調用
    /// 處理相機跟隨邏輯
    /// </summary>
    void LateUpdate()
    {
        // 確保目標存在
        if (target != null)
        {
            // 如果目標的Z坐標大於等於0（向前移動）
            if (target.position.z >= 0)
            {
                // 如果沒有震動，則正常跟隨
                if (shake == false)
                {
                    // 平滑插值計算相機X坐標位置
                    float oldX = posCamera.x;
                    posCamera.x = Mathf.Lerp(posCamera.x, target.position.x, 5 * Time.deltaTime);
                    
                    // 根據目標Y坐標確定相機Y坐標位置
                    float oldY = posCamera.y;
                    if (target.position.y >= 0)
                    {
                        posCamera.y = Mathf.Lerp(posCamera.y, target.position.y + height, 5 * Time.deltaTime);
                    }
                    else
                    {
                        posCamera.y = Mathf.Lerp(posCamera.y, 1 + height, 5 * Time.deltaTime);
                    }
                    
                    // 計算相機Z坐標位置（基於目標位置和距離）
                    float oldZ = posCamera.z;
                    posCamera.z = Mathf.Lerp(posCamera.z, target.position.z + distance, PlayerGameAttribute.gameAttribute != null ? PlayerGameAttribute.gameAttribute.speed : 5f * Time.deltaTime);
                    
                    // 應用計算出的位置
                    Vector3 oldTransformPos = transform.position;
                    transform.position = posCamera;
                    
                    // 記錄位置變化（每5個單位記錄一次）
                    if (Vector3.Distance(oldTransformPos, transform.position) > 5f)
                    {
                      //  Debug.Log($"[CameraFollow] 相機位置更新 - 舊位置: {oldTransformPos}, 新位置: {transform.position}");
                    }
                    
                    // 設置相機角度
                    angleCam.x = angle;
                    angleCam.y = Mathf.Lerp(angleCam.y, 0, 1 * Time.deltaTime);
                    angleCam.z = transform.eulerAngles.z;
                    transform.eulerAngles = Vector3.Lerp(transform.eulerAngles, angleCam, 1 * Time.deltaTime);
                }
                else
                {
                    // 相機正在震動中
                    // Debug.Log($"[CameraFollow] 相機震動中，跳過正常跟隨邏輯");
                }
            }
            // 如果目標Z坐標小於0（向後移動）
            else
            {
                // 使用固定位置跟隨
                Vector3 dummy = Vector3.zero;
                posCamera.x = Mathf.Lerp(posCamera.x, 0, 5 * Time.deltaTime);
                posCamera.y = Mathf.Lerp(posCamera.y, dummy.y + height, 5 * Time.deltaTime);
                posCamera.z = dummy.z + distance;
                transform.position = posCamera;
                
                // 保持當前角度
                angleCam.x = angle;
                angleCam.y = transform.eulerAngles.y;
                angleCam.z = transform.eulerAngles.z;
                transform.eulerAngles = angleCam;
                
                // Debug.Log($"[CameraFollow] 目標向後移動，使用固定位置跟隨");
            }
        }

    }


    #region Public Methods
    /// <summary>
    /// 重置相機位置和角度
    /// </summary>
    public void Reset()
    {
        bool oldShake = shake;
        shake = false;
        Vector3 dummy = Vector3.zero;
        posCamera.x = 0;
        posCamera.y = dummy.y + height;
        posCamera.z = dummy.z + distance;
        Vector3 oldPosition = transform.position;
        transform.position = posCamera;
        angleCam.x = angle;
        angleCam.y = transform.eulerAngles.y;
        angleCam.z = transform.eulerAngles.z;
        transform.eulerAngles = angleCam;
        
        Debug.Log($"[CameraFollow] 相機重置 - 震動狀態: {oldShake} -> {shake}, 舊位置: {oldPosition}, 新位置: {transform.position}");
    }

    /// <summary>
    /// 激活相機震動效果
    /// </summary>
    public void ActiveShake()
    {
        if (!shake)
        {
            shake = true;
            StartCoroutine(ShakeCamera());
        }
    }
    #endregion

    #region Coroutines
    /// <summary>
    /// 相機震動協程
    /// 在短時間內隨機偏移相機位置製造震動效果
    /// </summary>
    IEnumerator ShakeCamera()
    {
        float count = 0;
        Vector3 pos = Vector3.zero;
        Vector3 startPosition = transform.position;
        
        // 震動持續0.2秒
        while (count <= 0.2f)
        {
            count += 1 * Time.smoothDeltaTime;
            
            // 在小範圍內隨機偏移X軸位置
            pos.x = transform.position.x + Random.Range(-0.02f, 0.02f);
            pos.y = target != null ? target.position.y + height : transform.position.y; // Y軸位置跟隨目標
            pos.z = target != null ? target.position.z + distance : transform.position.z; // Z軸位置跟隨目標
            transform.position = pos;
            
            // // 每0.05秒記錄一次震動信息
            // if (count % 0.05f < Time.smoothDeltaTime)
            // {
            //     Debug.Log($"[CameraFollow] 震動中 - 進度: {count:F2}/0.2, 位置: {pos}");
            // }
            
            yield return 0; // 等待下一幀
        }
        
        // 震動結束後恢復原來的位置和角度
        transform.position = posCamera;
        posCamera.x = transform.position.x;
        if (target != null)
        {
            posCamera.y = target.position.y + height;
            posCamera.z = target.position.z + distance;
        }
        transform.position = posCamera;
        angleCam.x = angle;
        angleCam.y = transform.eulerAngles.y;
        angleCam.z = transform.eulerAngles.z;
        transform.eulerAngles = angleCam;
        shake = false;
    }
    #endregion
}
