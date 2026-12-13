using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioSource bgmSource;
    public AudioData data = new AudioData(); // 核心数据，存JSON用

    public enum AudioType { AtticSecrets, BalticLevity, AllsFairInLove }

    private void Awake()
    {
        // 1. 如果场景里已经有了一个实例，并且不是自己，就把自己（多出来的）销毁掉
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 2. 认自己为老大
        Instance = this;

        // 3. 核心：告诉 Unity，切换场景时不要销毁我
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ApplyAudio();
    }

    // 将数据应用到播放器
    public void ApplyAudio()
    {
        bgmSource.volume = data.volume;
        bgmSource.mute = data.isMute;
        PlaySong(data.songIndex);
    }

    // 供 UI 调用的修改方法
    public void SetVolume(float vol)
    {
        data.volume = vol;
        bgmSource.volume = vol;
    }

    public void SetMute(bool mute)
    {
        data.isMute = mute;
        bgmSource.mute = mute;
    }

    public void SetSong(int index)
    {
        data.songIndex = index;
        PlaySong(index);
    }

    private void PlaySong(int index)
    {
        AudioType type = (AudioType)index;
        AudioClip clip = Resources.Load<AudioClip>("Audio/" + type.ToString());
        if (clip != null)
        {
            bgmSource.clip = clip;
            bgmSource.Play();
            bgmSource.loop = true;
        }
        else
        {
            Debug.LogError($"找不到音频: {type}");
        }
    }
}
