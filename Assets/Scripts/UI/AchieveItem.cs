using System.Net.Mime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchieveItem : MonoBehaviour
{
    /// <summary>
    /// 成就图标显示组件
    /// </summary>
    [Header("UI组件")] [Tooltip("成就图标显示组件")] public Image ImageIcon;

    /// <summary>
    /// 成就描述文本组件
    /// </summary>
    [Tooltip("成就描述文本组件")] public TextMeshProUGUI TextDes;

    /// <summary>
    /// 进度条组件，用于显示成就完成进度
    /// </summary>
    [Tooltip("进度条组件")] public Slider ProgressSlider;

    /// <summary>
    /// 额外文本显示组件
    /// </summary>
    [Tooltip("额外文本显示组件")] public TextMeshProUGUI TextAdd;

    /// <summary>
    /// 购买按钮组件
    /// </summary>
    [Tooltip("购买按钮组件")] public Button BuyButton;

    /// <summary>
    /// 价格显示文本组件
    /// </summary>
    [Tooltip("价格显示文本组件")] public Text PriceText;

    public Sprite[] icons;

    private AchievementSystem.AchievementData achievementData;
    private AchievementSystem.AchievementType achievementType;
    float progress = 0f;

    /// <summary>
    /// 初始化成就项
    /// </summary>
    /// <param name="data">成就数据</param>
    public void Initialize(AchievementSystem.AchievementData data)
    {
        achievementData = data;
        achievementType = data.type;

        // 设置成就描述
        if (TextDes != null)
            TextDes.text = data.description;

        // 根据成就类型设置图标（这里只是示例，实际应根据具体需求设置）
        if (ImageIcon != null)
        {
            ImageIcon.sprite = GetIconByType(data.type);
        }

        // 更新UI状态
        UpdateUI();
    }

    /// <summary>
    /// 根据成就类型获取对应图标
    /// </summary>
    /// <param name="type">成就类型</param>
    /// <returns>对应图标的Sprite</returns>
    private Sprite GetIconByType(AchievementSystem.AchievementType type)
    {
        switch (type)
        {
            case AchievementSystem.AchievementType.DistanceBeginner:
                return icons[0];
            case AchievementSystem.AchievementType.CoinHunter:
                return icons[1];

            case AchievementSystem.AchievementType.EnduranceMaster:
                return icons[2];

            case AchievementSystem.AchievementType.LevelMaster:
                return icons[3];
            default:
                return icons[0];
        }
    }

    /// <summary>
    /// 更新UI显示
    /// </summary>
    public void UpdateUI()
    {
        if (achievementData == null) return;

        float slicerValue = 0;
        // 根据成就类型显示不同的实际数据
        switch (achievementType)
        {
            case AchievementSystem.AchievementType.DistanceBeginner:
                // 显示距离数据
                TextAdd.text =  GetDistanceData() + "/" + achievementData.commonParam;
                slicerValue = (float)GetDistanceData()/achievementData.commonParam;
                progress = slicerValue > 1?(float)1.0:slicerValue;
                break;
            case AchievementSystem.AchievementType.CoinHunter:
                // 显示金币数据
                TextAdd.text =  GetCoinData() + "/" + achievementData.commonParam;
                slicerValue = (float)GetCoinData()/achievementData.commonParam;
                progress = slicerValue > 1?(float)1.0:slicerValue;
                break;
            case AchievementSystem.AchievementType.EnduranceMaster:
                // 显示耐力数据
                TextAdd.text =  GetDistanceData() + "/"  + achievementData.commonParam;;
                slicerValue = (float)GetDistanceData()/achievementData.commonParam;
                progress = slicerValue > 1?(float)1.0:slicerValue;
                break;
            case AchievementSystem.AchievementType.LevelMaster:
                // 显示关卡数据
                TextAdd.text = GetLevelData() + "/"  + achievementData.commonParam;;
                slicerValue = (float)GetLevelData()/achievementData.commonParam;
                progress = slicerValue > 1?(float)1.0:slicerValue;
                break;
            default:
                TextAdd.text = "";
                break;
        }


        ProgressSlider.value = progress;

        // 移除之前的监听器
        BuyButton.onClick.RemoveAllListeners();

        if (achievementData.unlocked && !achievementData.rewardClaimed)
        {
            // 成就已解锁但奖励未领取
            if (PriceText != null)
                PriceText.text = achievementData.rewardCoins.ToString();

            BuyButton.interactable = true;
            BuyButton.onClick.AddListener(ClaimReward);
        }
        else if (achievementData.unlocked && achievementData.rewardClaimed)
        {
            // 成就已解锁且奖励已领取
            if (PriceText != null)
                PriceText.text = "已领取";
            BuyButton.interactable = false;
        }
        else
        {
            // 成就未解锁
            if (PriceText != null)
                PriceText.text = achievementData.rewardCoins.ToString();

            BuyButton.interactable = false;
        }
    }

    /// <summary>
    /// 领取奖励
    /// </summary>
    private void ClaimReward()
    {
        if (!achievementData.unlocked)
        {
            EventSystem.Trigger(EventNames.ShowFloatingText, new FloatingTextData("條件不滿足", 0,  Color.red));
            return;
        }
        if (AchievementSystem.Instance != null)
        {
            bool success = AchievementSystem.Instance.ClaimReward(achievementType);
            if (success)
            {
                UpdateUI(); // 更新界面状态
            EventSystem.Trigger(EventNames.ShowFloatingText, new FloatingTextData("恭喜！領取成功", 0,  Color.green));
            }
        }
    }

    private int GetDistanceData()
    {
        // 应该从游戏数据中获取实际距离
        return GameData.LoadTotalBestScore();
    }

    private int GetCoinData()
    {
        // 应该从游戏数据中获取实际金币数量
        return GameData.LoadCoin();
    }

    private int GetLevelData()
    {
        // 应该从关卡系统中获取三星关卡数量
        return LevelSystemManager.Instance.GetThreeStarLevelCount();
    }
}