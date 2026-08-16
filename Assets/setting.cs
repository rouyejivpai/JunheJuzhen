using System;
using Tools.Core;
using Tools.Runtime.Gameplay;
using Tools.Runtime.SceneFlow;
using Tools.Runtime.Gameplay.Scene;
using UnityEngine;
using UnityEngine.UI; // 添加对UI的引用

public class setting : MonoBehaviour
{
    public GameObject btn; // 改为public或在Inspector中序列化，以便赋值
    
    [Header("声音设置")]
    public Slider bgmSlider; // 控制BGM音量的滑动条
    public Slider sfxSlider; // 控制音效音量的滑动条
    public Slider mainVolumeSlider; // 控制主音量的滑动条
    
    private void Start()
    {
        // 初始化Slider的值并添加监听事件
        SyncSliders();
        if (Services.Get<AudioManager>() != null)
        {
            if (bgmSlider != null)
                bgmSlider.onValueChanged.AddListener(SetBGMVolume);
            if (sfxSlider != null)
                sfxSlider.onValueChanged.AddListener(SetSFXVolume);
            if (mainVolumeSlider != null)
                mainVolumeSlider.onValueChanged.AddListener(SetMainVolume);
        }
    }

    private void SyncSliders()
    {
        if (Services.Get<AudioManager>() != null)
        {
            if (bgmSlider != null)
            {
                bgmSlider.SetValueWithoutNotify(Services.Get<AudioManager>().GetBGMVolume());
            }
            if (sfxSlider != null)
            {
                sfxSlider.SetValueWithoutNotify(Services.Get<AudioManager>().GetSFXVolume());
            }
            if (mainVolumeSlider != null)
            {
                mainVolumeSlider.SetValueWithoutNotify(Services.Get<AudioManager>().GetMainVolume());
            }
        }
    }

    private void SetBGMVolume(float volume)
    {
        if (Services.Get<AudioManager>() != null)
        {
            Services.Get<AudioManager>().SetBGMVolume(volume);
        }
    }

    private void SetSFXVolume(float volume)
    {
        if (Services.Get<AudioManager>() != null)
        {
            Services.Get<AudioManager>().SetSFXVolume(volume);
        }
    }

    private void SetMainVolume(float volume)
    {
        if (Services.Get<AudioManager>() != null)
        {
            Services.Get<AudioManager>().SetMainVolume(volume);
        }
    }

    private void OnEnable()
    {
        SyncSliders(); // 在开启面板时同步滑块数值
        var s = Services.Get<SceneController>().currentScene;
        if (s is fightScene || s is TeachScene)
        {
            if (btn != null) btn.SetActive(true);
        }
        else
        {
            if (btn != null) btn.SetActive(false);
        }
    }

    private void OnDisable()
    {
        Services.Get<SaveManager>().SaveSettings();
    }
}



