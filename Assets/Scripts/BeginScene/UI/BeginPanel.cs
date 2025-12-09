using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{

    public Button btnStart;
    public Button btnSetting;
    public Button btnAbout;
    public Button btnQuit;


    public override void Init()
    {
        //  开始界面4个按钮监听
        btnStart.onClick.AddListener(() =>
        {
            //  选角,转摄像机
            //  获取主摄像机上的控制摄像机脚本,然后直接调用方法,这个挺方便的
            Camera.main.GetComponent<CameraAnimator>().TurnLeft(() =>
            {
                //  显示选角UI
                UIManager.Instance.ShowPanel<ChooseHeroPanel>();
            });

            //  隐藏自己
            UIManager.Instance.HideMe<BeginPanel>();
        });

        //  设置面板
        btnSetting.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPanel<SettingPanel>();
        });

        //  关于面板
        btnAbout.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPanel<AboutPanel>();
        });

        //  退出
        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
