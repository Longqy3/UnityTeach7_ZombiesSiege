using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseScenePanel : BasePanel
{
    public Button btnLeft;
    public Button btnRight;
    public Button btnBack;
    public Button btnStart;

    public Image imgScene;
    public Text txtInfo;

    //  当前场景索引
    private int nowIndex;
    //  当前索引的场景数据
    private SceneInfo nowSceneInfo;


    public override void Init()
    {
        btnLeft.onClick.AddListener(() =>
        {
            nowIndex--;
            if(nowIndex < 0)
            {
                nowIndex = GameDataMgr.Instance.sceneInfoList.Count - 1;
            }
            ChangeScene();
        });

        btnRight.onClick.AddListener(() =>
        {
            nowIndex++;
            if (nowIndex > GameDataMgr.Instance.sceneInfoList.Count - 1)
            {
                nowIndex = 0;
            }
            ChangeScene();
        });

        btnBack.onClick.AddListener(() =>
        {
            UIManager.Instance.HideMe<ChooseScenePanel>();
            UIManager.Instance.ShowPanel<ChooseHeroPanel>();
        });

        //  开始按钮,切换场景并初始化场景信息
        btnStart.onClick.AddListener(() =>
        {
            UIManager.Instance.HideMe<ChooseScenePanel>();
            //  这里要用异步加载,加载完之后才能初始化游戏场景
            //  游戏场景没加载完就初始化会出现对象找不到的情况
            AsyncOperation ao = SceneManager.LoadSceneAsync(nowSceneInfo.sceneName);
            Debug.Log(nowSceneInfo.name);
            //  这个参数不重要的,相当于异步加载完这个对象后才调用该事件
            ao.completed += (obj) =>
            {
                GameLevelMgr.Instance.InitInfo(nowSceneInfo);
            };
        });

        //  一开始也需要初始化一次
        ChangeScene();
    }

    public void ChangeScene()
    {
        nowSceneInfo = GameDataMgr.Instance.sceneInfoList[nowIndex];
        imgScene.sprite = Resources.Load<Sprite>(nowSceneInfo.imgRes);
        txtInfo.text = "名称:\n" + nowSceneInfo.name + "\n\n描述:\n" + nowSceneInfo.tips;
    }
}
