using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class AchievePanel : MonoBehaviour
{
    public Transform content;
    public GameObject achievePrefab;

    public Button closeBtn;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnEnable()
    {
        StartCoroutine(InitAchievements());
    }

    IEnumerator InitAchievements()
    {
        yield return null;
        InitializeAchievements();
    }

    /// <summary>
    /// 初始化成就列表
    /// </summary>
    void InitializeAchievements()
    {
        // 检查是否有成就系统实例
        if (AchievementSystem.Instance != null)
        {
            // 從最後一個子物件開始銷毀，避免索引錯誤
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                Destroy(content.GetChild(i).gameObject);
            }
            // 遍历所有成就数据
            foreach (var achievementData in AchievementSystem.Instance.achievements)
            {
                // 创建成就预制件实例
                GameObject achieveItem = Instantiate(achievePrefab, content);

                // 获取成就项组件
                AchieveItem achieveItemComponent = achieveItem.GetComponent<AchieveItem>();
                if (achieveItemComponent != null)
                {
                    // 初始化成就项
                    achieveItemComponent.Initialize(achievementData);
                }
            }
        }
    }
}