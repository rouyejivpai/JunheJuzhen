using System;
using System.Collections.Generic;
using Tools.Core;
using UnityEngine;

[Serializable]
public enum AudioType
{
    BGM,
    SFX,
    SplitSFX
}
[Serializable]
public struct AudioClipData
{
    public string Name;
    public AudioType Type;
    public AudioClip Clip;
}
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    public List<AudioClipData> AudioDic = new List<AudioClipData>();
    public Dictionary<string, List<AudioClipData>> AudioDic2 = new Dictionary<string, List<AudioClipData>>();
    private void Awake()
    {
        Services.Register(this);
        //初始化字典
        foreach (var data in AudioDic)
        {
            if (!AudioDic2.ContainsKey(data.Name))
            {
                AudioDic2[data.Name] = new List<AudioClipData>();
            }
            AudioDic2[data.Name].Add(data);
        }
    }
    
    
    public void PlayBGM(AudioClip clip)
    {
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }

    public void SetBGMVolume(float volume)
    {
        if (bgmSource != null)
        {
            bgmSource.volume = volume;
        }
    }

    public float GetBGMVolume()
    {
        return bgmSource != null ? bgmSource.volume : 1f;
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = volume;
        }
    }

    public float GetSFXVolume()
    {
        return sfxSource != null ? sfxSource.volume : 1f;
    }

    private float cachedMainVolume = 1f;

    public void SetMainVolume(float volume)
    {
        cachedMainVolume = volume;
        AudioListener.volume = volume;
    }

    public float GetMainVolume()
    {
        return cachedMainVolume;
    }

    public void PlaySplitSFX(AudioClip clip)
    {
        if (clip == null) return;
        
        float length = clip.length;
        int segments = Mathf.CeilToInt(length);
        if (segments <= 0) return;
        
        int randomSegment = UnityEngine.Random.Range(0, segments);
        
        int samplesPerSec = clip.frequency;
        int samplesLength = samplesPerSec; 
        
        int startSample = randomSegment * samplesPerSec;
        if (startSample + samplesLength > clip.samples)
        {
            samplesLength = clip.samples - startSample;
        }
        
        if (samplesLength <= 0) return;
        
        AudioClip newClip = AudioClip.Create($"{clip.name}_segment_{randomSegment}", samplesLength, clip.channels, clip.frequency, false);
        float[] data = new float[samplesLength * clip.channels];
        clip.GetData(data, startSample);
        newClip.SetData(data, 0);
        
        sfxSource.PlayOneShot(newClip);
        Destroy(newClip, 1.5f);
    }

    public void play(string clipName)
    {
        if (!AudioDic2.TryGetValue(clipName, out var dataList) || dataList.Count == 0) return;
        var data = dataList[UnityEngine.Random.Range(0, dataList.Count)];

        if (data.Type == AudioType.BGM)
        {
            PlayBGM(data.Clip);
        }
        else if (data.Type == AudioType.SplitSFX)
        {
            PlaySplitSFX(data.Clip);
        }
        else
        {
            PlaySFX(data.Clip);
        }
        
    }
}