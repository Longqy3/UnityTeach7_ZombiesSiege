using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    public Image imgHp;
    public float hpW = 870;

    public TextMeshProUGUI txtHp;
    public TextMeshProUGUI txtWave;
    public TextMeshProUGUI txtMoney;

    //public Button btnQuit;
    //  下方造塔点的父对象,主要用来控制显隐
    public Transform botTrans;
    //  管理造塔点的三个复合控件
    public List<TowerBtn> towerBtns = new List<TowerBtn>();

    //  当前造塔点的信息,这里是通过面板来绑定一个最近接触的造塔点信息,然后更新该造塔点的建造等内容
    private TowerPoint nowSelTowerPoint;




    public override void Init()
    {
        //  一开始先隐藏造塔UI
        botTrans.gameObject.SetActive(false);

        //btnQuit.onClick.AddListener(() =>
        //{
        //    //  要自己先隐藏,因为canvas不删除的
        //    //  后面修改的时候改为菜单退出好一点
        //    SceneManager.LoadScene("BeginScene");
        //});

        //  锁定鼠标到窗口内
        //  这个是只锁到游戏窗口里面,还没隐藏
        Cursor.lockState = CursorLockMode.Confined;
        
    }

    protected override void Update()
    {
        //  为什么这样写都能继承父类的Update?
        //  原来是不能的
        base.Update();

        //  检测暂停机制
        CheckPause();
        

        //  根据下方界面的显示来检测键盘输入,没出现下方UI就不用检测
        if (!botTrans.gameObject.activeSelf)
            return;

        //  检测键盘输入,选择炮塔以及升级
        //  该点没有建过塔的情况
        if (nowSelTowerPoint.nowTowerInfo == null)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[0]);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[1]);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[2]);
            }
        }
        else  //  该点建过塔的情况
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.nowTowerInfo.nextLev);
            }
        }
    }

   


    /// <summary>
    /// 更新造塔点的信息,无塔则显示3个选项,有塔则显示进化塔选项
    /// </summary>
    /// <param name="point"></param>
    public void UpdateSelTower(TowerPoint point)
    {
        //  如果传空就视为退出,隐藏面板,自己定的规则
        if(point == null)
        {
            botTrans.gameObject.SetActive(false);
        }
        else
        {
            //  需要先激活父类对象
            botTrans.gameObject.SetActive(true);

            //  根据造塔点的信息决定界面上显示的内容
            nowSelTowerPoint = point;
            if (nowSelTowerPoint.nowTowerInfo == null)
            {
                for (int i = 0; i < towerBtns.Count; i++)
                {
                    //  激活3个可选图标
                    towerBtns[i].gameObject.SetActive(true);
                    //  初始化图标
                    towerBtns[i].InitInfo(nowSelTowerPoint.chooseIDs[i], "数字键" + (i + 1).ToString());
                }
            }
            //  这是已经有塔的情况下,先隐藏三个图标,再显示中间图标,并初始化图标为当前塔的进化对象
            else
            {
                for (int i = 0; i < towerBtns.Count; i++)
                {
                    towerBtns[i].gameObject.SetActive(false);
                }
                towerBtns[1].gameObject.SetActive(true);
                towerBtns[1].InitInfo(nowSelTowerPoint.nowTowerInfo.nextLev, "F键升级");
            }
        }
    }


    /// <summary>
    /// 更新血量数字及其UI显示
    /// </summary>
    /// <param name="hp"></param>
    /// <param name="maxHp"></param>
    public void UpdateTowerHp(int hp, int maxHp)
    {
        txtHp.text = hp + " / " + maxHp;
        (imgHp.transform as RectTransform).sizeDelta = new Vector2((float)hp / maxHp * hpW, 78);
    }


    /// <summary>
    /// 更新波数显示
    /// </summary>
    /// <param name="nowNum"></param>
    /// <param name="maxNum"></param>
    public void UpdateWaveNum(int nowNum, int maxNum)
    {
        txtWave.text = nowNum + " / " + maxNum;
    }


    /// <summary>
    /// 更新金钱显示
    /// </summary>
    /// <param name="money"></param>
    public void UpdateMoney(int money)
    {
        txtMoney.text = money.ToString();
    }

    //  检查暂停
    public void CheckPause()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (GameLevelMgr.Instance.isPaused)
            {
                GameLevelMgr.Instance.ResumeGame();
                UIManager.Instance.HideMe<GameSettingPanel>();
            }
            else
            {
                GameLevelMgr.Instance.PauseGame();
                UIManager.Instance.ShowPanel<GameSettingPanel>(() =>
                {
                    //  为了暂停怪物移动逻辑与画面显隐效果才加的回调函数
                    Time.timeScale = 0f;
                });
            }

        }
    }
}
