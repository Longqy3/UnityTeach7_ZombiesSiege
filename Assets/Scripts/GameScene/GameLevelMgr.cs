using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameLevelMgr
{
    private static GameLevelMgr instance = new GameLevelMgr();
    public static GameLevelMgr Instance => instance;

    //  游戏内的角色信息,主要是有游戏内的金币,动画状态机
    public PlayerObject player;

    //  感觉在出怪点直接用一个变量计数,死了再减会不会好点?
    //  所有出怪点
    public List<MonsterPoint> points = new List<MonsterPoint>();
    //  记录当前还有多少波怪
    private int nowWaveNum = 0;
    //  记录一共有多少波怪
    private int maxWaveNum = 0;
    //  记录当前场景上存在的怪物数量
    //public int nowMonsterNum = 0;
    //  用List记录场上的怪物数量
    public List<MonsterObject> monsterList = new List<MonsterObject>();

    //  暂停游戏变量
    public bool isPaused { get; private set; }


    private GameLevelMgr() { }


    //  继续游戏方法
    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

    }

    //  暂停游戏方法
    public void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }


    /// <summary>
    /// 炮塔寻找 多个 满足距离的怪物
    /// </summary>
    /// <param name="pos"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public List<MonsterObject> FindMonsters(Vector3 pos, int range)
    {
        //  这种方式是直接锁定范围内的敌人进行攻击的,我还以为是非锁定的攻击
        List<MonsterObject> list = new List<MonsterObject>();
        for (int i = 0; i < monsterList.Count; i++)
        {
            if (!monsterList[i].isDead && Vector3.Distance(monsterList[i].transform.position, pos) < range)
            {
                list.Add(monsterList[i]);
            }
        }
        return list;
    }

    /// <summary>
    /// 炮塔寻找 单个 满足距离的怪物
    /// </summary>
    /// <param name="pos"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public MonsterObject FindMonster(Vector3 pos, int range)
    {
        for (int i = 0; i < monsterList.Count; i++)
        {
            //  给炮塔用于判断攻击目标的
            //  感觉不需要判断死亡都可以了
            if ( !monsterList[i].isDead && Vector3.Distance(monsterList[i].transform.position, pos) < range)
            {
                return monsterList[i];
            }
        }
        return null;
    }

    /// <summary>
    ///  记载场上怪物到List中
    /// </summary>
    /// <param name="obj"></param>
    public void AddMonster(MonsterObject obj)
    {
        monsterList.Add(obj);
    }

    /// <summary>
    ///  移除List中的指定怪物
    /// </summary>
    /// <param name="obj"></param>
    public void RemoveMoster(MonsterObject obj)
    {
        monsterList.Remove(obj);
    }

    //  过场景清理内存信息
    public void ClearInfo()
    {
        points.Clear();
        monsterList.Clear();
        nowWaveNum = maxWaveNum = 0;
        player = null;
    }

    //  切换场景时动态创建玩家
    //  更新初试信息:保护区血量, 镜头控制, 角色信息
    public void InitInfo(SceneInfo info)
    {
        //  显示游戏界面UI
        UIManager.Instance.ShowPanel<GamePanel>();
        //  获取选中角色的信息
        RoleInfo roleinfo = GameDataMgr.Instance.nowSelRole;
        //  获取角色出生点
        Transform heroPos = GameObject.Find("HeroBornPos").transform;
        //  实例化玩家预设体并初始化
        GameObject heroObj = GameObject.Instantiate(Resources.Load<GameObject>(roleinfo.res), 
                                                    heroPos.position, heroPos.rotation);
        //  摄像机设置
        //Camera.main.GetComponent<CameraMove>().SetTarget(heroObj.transform);
        //Camera.main.GetComponent<CameraMove>().SetPlayer(player);

        //  初始化玩家信息
        //  PlayerObject里的money是游戏内建造炮塔的钱,不是购买角色的钱,别混淆了
        player = heroObj.GetComponent<PlayerObject>();
        player.InitPlayerInfo(roleinfo.atk, info.money, roleinfo.type);

        Camera.main.GetComponent<CameraMove>().SetTarget(heroObj.transform);
        Camera.main.GetComponent<CameraMove>().SetPlayer(player);

        //  初始化保护区血量
        MainTowerObject.Instance.UpdateHp(info.towerHp, info.towerHp);
    }



    //  对场上的怪物计数
    //public void ChangeMonsterNum(int num)
    //{
    //    nowMonsterNum += num;
    //}

    //  更新当前波数
    //  感觉直接-1就行了,不需要参数
    public void ChangeNowWaveNum()
    {
        nowWaveNum--;
        UIManager.Instance.GetPanel<GamePanel>().UpdateWaveNum(nowWaveNum, maxWaveNum);
    }

    //  更新最大波数
    public void UpdateMaxNum(int num)
    {
        maxWaveNum += num;
        nowWaveNum = maxWaveNum;
        UIManager.Instance.GetPanel<GamePanel>().UpdateWaveNum(nowWaveNum, maxWaveNum);
    }

    //  检查游戏是否结束
    public bool CheckOver()
    {
        //  检查出怪点波数
        foreach(var m in points)
        {
            if (!m.CheckOver())
                return false;
        }
        //  检查场上怪物数量
        if( monsterList.Count != 0)
        {
            return false;
        }

        //Debug.Log("游戏胜利");
        //  但直接测这两个变量然后好像就可以了?
        return true;
    }

    //  添加出怪点
    public void AddMosterPoint(MonsterPoint point)
    {
        points.Add(point);
    }
}
