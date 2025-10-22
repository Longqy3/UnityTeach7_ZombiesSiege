using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKMusic : MonoBehaviour
{
    private static BKMusic instance;
    public static BKMusic Instance => instance;

    private AudioSource bkSource;
    private MusicData musicData;

    private void Awake()
    {
        instance = this;
        bkSource = GetComponent<AudioSource>();
        musicData = GameDataMgr.Instance.musicData;
        SetIsOpen(musicData.musicOpen);
        ChangeValue(musicData.musicValue);
    }




    //  感觉没必要封装,外面哪里还能用到?
    //  记起来了,面板里修改是要用这个的,这里只是刚打开时读取用户保存的音乐数据

    //  开关背景音乐
    public void SetIsOpen(bool isOpen)
    {
        bkSource.mute = !isOpen;
    }

    //  调用背景音乐大小
    public void ChangeValue(float v)
    {
        bkSource.volume = v;
    }
}
