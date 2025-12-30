using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class SoundManager : SingletonMono<SoundManager> 
{
    /// <summary>
    /// 聲音組類，用於關聯音頻剪輯和聲音名稱
    /// </summary>
    [System.Serializable]
    public class SoundGroup
    {
        public AudioClip audioClip;   // 音頻剪輯
        public string soundName;      // 聲音名稱
    }
    
    [Header("背景音樂設置")]
    public AudioClip BGSound;              // 默認背景音樂
    public AudioClip BGSoundSpecial;       // 特殊背景音樂
    public AudioSource bgmSound;           // 背景音樂音頻源
    public AudioSource SFXSound;           // 音效音頻源

    [Header("音效列表")]
    public List<SoundGroup> sound_List = new List<SoundGroup>(); // 音效列表
    
    int FirstLaunch = 0;  // 是否首次啟動標識


    protected  void Awake()
    {
        // 檢查是否首次啟動遊戲
        FirstLaunch = PlayerPrefs.GetInt("FirstLaunch");
        // 首次啟動時設置默認音量
        if (FirstLaunch == 0)
        {
            PlayerPrefs.SetFloat("SFXVolume", 1);
            PlayerPrefs.SetFloat("musicVolume", 1);
            PlayerPrefs.SetInt("FirstLaunch", 1);
            Debug.Log("[SoundManager] Start: First launch, setting default volumes");
        }
        
        // 加載音量設置並啟動背景音樂
        loadVolumen();
        StartCoroutine(StartBGM());
    }

    public float GetSFXVolume()
    {
        return PlayerPrefs.GetFloat("SFXVolume");
    }

    public float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat("musicVolume");
    }
    /// <summary>
    /// 加載音量設置並應用到音頻源
    /// </summary>
    public void loadVolumen()
    {
        // 設置音效和背景音樂的音量
        SFXSound.volume = GetSFXVolume();
        bgmSound.volume = GetMusicVolume();
        
    }

    /// <summary>
    /// 當音效音量滑塊更新時調用
    /// </summary>
    public void OnSFXVolumeSliderUpdated(float SFXVolume)
    {
        // 應用到音頻源
        SFXSound.volume = SFXVolume;
    }

    /// <summary>
    /// 當音樂音量滑塊更新時調用
    /// </summary>
    public void OnMusicVolumeSliderUpdated(float musicVolume)
    {
        // 應用到音頻源
        bgmSound.volume = musicVolume;
    }

    /// <summary>
    /// 當音頻數據更新時調用，保存音量設置
    /// </summary>
    public void OnAudioDataUpdated( float SFXVolume, float musicVolume)
    {
        Debug.Log("[SoundManager] OnAudioDataUpdated: Saving audio settings - SFX: " + SFXVolume + ", Music: " + musicVolume);
        // 保存音量設置到玩家偏好
        PlayerPrefs.SetFloat("SFXVolume", SFXVolume);
        PlayerPrefs.SetFloat("musicVolume", musicVolume);
    }


    #region Sound Playing Methods
    /// <summary>
    /// 播放指定名稱的音效
    /// </summary>
    /// <param name="_soundName">音效名稱</param>
    public void PlayingSound(string _soundName)
    {
        // 查找並播放對應的音效
        int soundIndex = FindSound(_soundName);
        if (soundIndex < sound_List.Count)
        {
            SFXSound.PlayOneShot(sound_List[soundIndex].audioClip);
        }

    }

    /// <summary>
    /// 播放指定的音頻剪輯
    /// </summary>
    /// <param name="_soundName">音頻剪輯</param>
    public void PlayingAudioClip(AudioClip _soundName)
    {
        // 直接播放音頻剪輯
        SFXSound.PlayOneShot(_soundName);
    }

    /// <summary>
    /// 查找指定名稱的音效在列表中的索引
    /// </summary>
    /// <param name="_soundName">要查找的音效名稱</param>
    /// <returns>音效在列表中的索引，如果未找到則返回列表長度</returns>
    private int FindSound(string _soundName)
    {
        int i = 0;
        // 遍歷音效列表查找匹配的音效名稱
        while( i < sound_List.Count )
        {
            if(sound_List[i].soundName == _soundName)
            {
                return i;    
            }
            i++;
        }
        return i;
    }
    #endregion

    #region Background Music Methods
    /// <summary>
    /// 啟動默認背景音樂
    /// </summary>
    public IEnumerator StartBGM()
    {
        // 延遲0.5秒後播放背景音樂
        yield return new WaitForSeconds(0.5f);
        bgmSound.clip = BGSound;
        bgmSound.Play();
    }

    /// <summary>
    /// 啟動特殊背景音樂
    /// </summary>
    public IEnumerator StartBGMSpecial()
    {
        Debug.Log("[SoundManager] StartBGMSpecial: Starting special background music");
        // 延遲0.5秒後播放特殊背景音樂
        yield return new WaitForSeconds(0.5f);
        bgmSound.clip = BGSoundSpecial;
        bgmSound.Play();
        Debug.Log("[SoundManager] StartBGMSpecial: Special background music started");
    }
    #endregion
}
