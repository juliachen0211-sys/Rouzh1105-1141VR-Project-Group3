
using System;
using UnityEngine;
using UnityEngine.UI;

public class SoundSettingPanel : MonoBehaviour
{

    [Header("音量控制")] public Slider musicVolumeSlider = null; // 音乐音量滑块
    public Slider SFXVolumeSlider = null; // 音效音量滑块

    public Button sureBtn;

    public Button addMusciBtn;
    public Button subMusicBtn;
    public Button subSFXBtn;
    public  Button addSFXBtn;
    public void Start()
    {
        SFXVolumeSlider.onValueChanged.AddListener(OnSFXVolumeSliderUpdated);
        musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeSliderUpdated);
        sureBtn.onClick.AddListener(OnAudioDataUpdated);
        addMusciBtn.onClick.AddListener(AddMusciBtn);
        subMusicBtn.onClick.AddListener(SubMusicBtn);
        subSFXBtn.onClick.AddListener(SubSFXBtn);
        addSFXBtn.onClick.AddListener(AddSFXBtn);
    }

    private void OnEnable()
    {
        loadVolumen();
    }

    /// <summary>
    /// 加载音量设置并应用到音频源
    /// </summary>
    public void loadVolumen()
    {
        // 更新UI滑块的值
        if (SFXVolumeSlider != null)
            SFXVolumeSlider.value = SoundManager.Instance.GetSFXVolume();
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = SoundManager.Instance.GetMusicVolume();
    }

    /// <summary>
    /// 当音效音量滑块更新时调用
    /// </summary>
    public void OnSFXVolumeSliderUpdated(float SFXVolume)
    {
        SoundManager.Instance.OnSFXVolumeSliderUpdated(SFXVolume);
    }

    /// <summary>
    /// 当音乐音量滑块更新时调用
    /// </summary>
    public void OnMusicVolumeSliderUpdated(float musicVolume)
    {
        SoundManager.Instance.OnMusicVolumeSliderUpdated(musicVolume);
    }

    /// <summary>
    /// 当音频数据更新时调用，保存音量设置
    /// </summary>
    public void OnAudioDataUpdated()
    {
        SoundManager.Instance.OnAudioDataUpdated(SFXVolumeSlider.value, musicVolumeSlider.value);
        var anim = this.GetComponent<Animator>();

        if (anim == null)
        {
            Debug.LogWarning("[UIManager] DisappearWindow: Window has no Animator component");
            return;
        }
        this.gameObject.SetActive(false);
        anim.SetTrigger("Disappear");
    }

    public void AddMusciBtn()
    {
        float sub = SoundManager.Instance.GetMusicVolume();
        sub+=0.1f;
        if (sub > 1f)
        {
            sub = 1f;
        }   
        SoundManager.Instance.OnMusicVolumeSliderUpdated(sub);
        musicVolumeSlider.value = sub;
        SoundManager.Instance.OnAudioDataUpdated(SFXVolumeSlider.value, musicVolumeSlider.value);
    }
    
    public void SubMusicBtn()
    {
        float sub = SoundManager.Instance.GetMusicVolume();
        sub-=0.1f;
        if (sub < 0f)
        {
            sub = 0f;
        }
        SoundManager.Instance.OnMusicVolumeSliderUpdated(sub);
        musicVolumeSlider.value = sub;
        SoundManager.Instance.OnAudioDataUpdated(SFXVolumeSlider.value, musicVolumeSlider.value);
    }

    public void SubSFXBtn()
    {
        float sub = SoundManager.Instance.GetSFXVolume();
        sub-=0.1f;
        if (sub < 0f)
        {
            sub = 0f;
        }
        SoundManager.Instance.OnSFXVolumeSliderUpdated(sub);
        SFXVolumeSlider.value = sub;
        SoundManager.Instance.OnAudioDataUpdated(SFXVolumeSlider.value, musicVolumeSlider.value);
    }
    
    public void AddSFXBtn()
    {
        float addVaule = SoundManager.Instance.GetSFXVolume();
        addVaule+=0.1f;
        if (addVaule > 1f)
        {
            addVaule = 1f;
        }
        SoundManager.Instance.OnSFXVolumeSliderUpdated(addVaule);
        SFXVolumeSlider.value = addVaule;
        SoundManager.Instance.OnAudioDataUpdated(SFXVolumeSlider.value, musicVolumeSlider.value);
    }
}
