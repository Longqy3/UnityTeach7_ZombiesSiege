using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseHeroPanel : BasePanel
{
    //  五个按钮:左转,右转,返回主菜单,开始游戏,解锁角色
    public Button btnLeft;
    public Button btnRight;
    public Button btnBack;
    public Button btnStart;
    public Button btnUnLock;

    //  三个文本:总金钱,解锁角色所需金钱,角色名称
    public Text TxtName;
    public Text TxtMoneyA;
    public Text TxtUnLock;

    //  当前显示的角色模型
    private GameObject heroObj;
    //  当前角色模型的信息
    private RoleInfo nowRoleData;
    //  当前角色的索引
    private int nowIndex;


    //  角色预设体位置
    private Transform heroPos;
    public override void Init()
    {
        //  获取场景上预设体的点并创建默认模型
        heroPos = GameObject.Find("HeroPos").transform;
        ChangeHero();

        //  更新左上角的钱
        TxtMoneyA.text = GameDataMgr.Instance.playerData.haveMoney.ToString();

        btnLeft.onClick.AddListener(() =>
        {
            --nowIndex;
            if (nowIndex < 0)
                nowIndex = GameDataMgr.Instance.roleInfoList.Count - 1;
            //  创建模型
            ChangeHero();
        });

        btnRight.onClick.AddListener(() =>
        {
            ++nowIndex;
            if (nowIndex > GameDataMgr.Instance.roleInfoList.Count - 1)
                nowIndex = 0;
            //  创建模型
            ChangeHero();
        });

        btnBack.onClick.AddListener(() =>
        {

            //  旋转动画
            Camera.main.GetComponent<CameraAnimator>().TurnRight(() =>
            {
                UIManager.Instance.ShowPanel<BeginPanel>();
            });

            //  隐藏自己,这个刚开始放动画里面了,怪不得延迟隐藏
            UIManager.Instance.HideMe<ChooseHeroPanel>();
            //  还得删模型,可以立即删除
            DestroyImmediate(heroObj);
            heroObj = null;
        });

        btnStart.onClick.AddListener(() =>
        {
            //  记录当前选中的角色
            GameDataMgr.Instance.nowSelRole = nowRoleData;
            //  隐藏自己,切到场景选择界面
            UIManager.Instance.HideMe<ChooseHeroPanel>();
            UIManager.Instance.ShowPanel<ChooseScenePanel>();
            //  还得删模型,可以立即删除
            DestroyImmediate(heroObj);
            heroObj = null;
        });

        //  解锁角色
        btnUnLock.onClick.AddListener(() =>
        {
            //  获取账户信息
            PlayerData role = GameDataMgr.Instance.playerData;
            if (role.haveMoney >= nowRoleData.lockMoney)
            {
                //  减金额
                role.haveMoney -= nowRoleData.lockMoney;
                //  将解锁角色的id存入账户信息并保存数据
                role.buyHero.Add(nowRoleData.id);
                GameDataMgr.Instance.SavePlayerData();
                //  减完数额更新显示
                TxtMoneyA.text = role.haveMoney.ToString();
                //  更新两个按钮,直接调用方法
                UpdateLockBtn();
                //  提示购买成功
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("购买成功");
            }
            else
            {
                //  提示无法购买
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("金钱不足");
            }
        });
    }

    private void ChangeHero()
    {
        //  先删除,感觉不需要判断是否存在?因为刚进的时候默认创建一个模型了的
        Destroy(heroObj);
        heroObj = null;
        //  获取当前角色模型的索引并实例化该模型
        nowRoleData = GameDataMgr.Instance.roleInfoList[nowIndex];
        heroObj = Instantiate(Resources.Load<GameObject>(nowRoleData.res), 
                                                         heroPos.position, heroPos.rotation);
        //  还要改角色名称
        TxtName.text = nowRoleData.tips;
        //  更新购买显示
        UpdateLockBtn();

        //  把角色逻辑的脚本隐藏掉,防止乱动,这是游戏中的脚本
        heroObj.GetComponent<PlayerObject>().enabled = false;
    }
    private void UpdateLockBtn()
    {
        //  这样看好像一开始免费的角色不会进入到buyHero的链表里,因为数据是要买一次后才保存
        //  所以链表里只有购买的角色id,但这样也能进入已解锁的逻辑
        //  看看后面是否需要再用链表做其他事了
        if(nowRoleData.lockMoney > 0 && !GameDataMgr.Instance.playerData.buyHero.Contains(nowRoleData.id))
        {
            TxtUnLock.text = "￥ " + nowRoleData.lockMoney;
            //  这里选择不隐藏开始按钮,改变颜色的显示好一点
            //  因为要保持其他状态下的颜色,只改一种情况,所以需要取出来原本的数据,然后单独改变目标项数据
            //ColorBlock cb = btnStart.colors;
            //cb.normalColor = new Color(143f / 255f, 143f / 255f, 143f / 255f, 180f / 255f);
            //btnStart.colors = cb;
            //  直接锁定开始按钮就行了,有点蠢
            btnStart.interactable = false;
            //  还要把解锁按钮解开
            btnUnLock.interactable = true;
            //  该解锁按钮样式
            TxtUnLock.color = new Color(1, 187f / 255f, 0, 1);
            TxtUnLock.fontSize = 100;
        }
        else
        {
            btnUnLock.interactable = false;
            btnStart.interactable = true;
            TxtUnLock.text = "已解锁";
            TxtUnLock.color = new Color(1, 0, 0, 1);
            TxtUnLock.fontSize = 80;
        }
    }
}
