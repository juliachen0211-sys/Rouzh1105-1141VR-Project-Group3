using UnityEngine;
using System.Collections.Generic;

public class GameData : MonoBehaviour {

	public static void SaveCoin(int coin){
		PlayerPrefs.SetInt ("Coin", coin);
	}
	
	public static int LoadCoin()
	{
		return PlayerPrefs.GetInt ("Coin");
	}

	public static void SaveLife(int Life)
	{
		PlayerPrefs.SetInt("Life", Life);
	}

	public static int LoadLife()
	{
		return PlayerPrefs.GetInt("Life");
	}
	
    // 保存累計最佳分數
    public static void SaveTotalBestScore(int score)
    {
        PlayerPrefs.SetInt("TotalBestScore", score);
    }

    // 加載累計最佳分數
    public static int LoadTotalBestScore()
    {
        return PlayerPrefs.GetInt("TotalBestScore");
    }

    // 保存特定關卡的最佳距離
    public static void SaveLevelBestDistance(int level, int distance)
    {
        PlayerPrefs.SetInt("LevelBestDistance_" + level, distance);
    }

    // 加載特定關卡的最佳距離
    public static int LoadLevelBestDistance(int level)
    {
        return PlayerPrefs.GetInt("LevelBestDistance_" + level, 0);
    }

    // 加載所有關卡的最佳距離
    public static Dictionary<int, int> LoadAllLevelBestDistances()
    {
        Dictionary<int, int> levelDistances = new Dictionary<int, int>();
        
        // 遍歷可能的關卡編號（假設最多100個關卡）
        for (int i = 0; i < 100; i++)
        {
            int distance = LoadLevelBestDistance(i);
            if (distance > 0)
            {
                levelDistances[i] = distance;
            }
        }
        
        return levelDistances;
    }
}
