using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button btnClose;
    public Toggle togMusic;
    public Toggle togSound;
    public Slider sldMusic;
    public Slider sldSound;
    private MusicData data;


    public override void Init()
    {
        //  初始化面板,使控件与保存的数据一致
        data = GameDataMgr.Instance.musicData;
        togMusic.isOn = data.musicOpen;
        togSound.isOn = data.soundOpen;
        sldMusic.value = data.musicValue;
        sldSound.value = data.soundValue;

        btnClose.onClick.AddListener(() =>
        {
            //  保存数据到文件中
            GameDataMgr.Instance.SaveMusicData();
            //  删除面板
            UIManager.Instance.HideMe<SettingPanel>(false);
        });

        //  背景音乐开关
        togMusic.onValueChanged.AddListener((v) =>
        {
            BKMusic.Instance.SetIsOpen(v);
            //  记录开关数据
            GameDataMgr.Instance.musicData.musicOpen = v;
        });

        //  背景音效开关
        togSound.onValueChanged.AddListener((v) =>
        {
            //  只记录数据开关
            GameDataMgr.Instance.musicData.soundOpen = v;
        });

        //  音乐大小
        sldMusic.onValueChanged.AddListener((v) =>
        {
            BKMusic.Instance.ChangeValue(v);
            GameDataMgr.Instance.musicData.musicValue = v;
        });

        //  音效大小
        sldSound.onValueChanged.AddListener((v) =>
        {
            GameDataMgr.Instance.musicData.soundValue = v;
        });

        //  感觉关闭时候再全部设置并保存会更好一点
        //  但代码量是一样的
    }
}
