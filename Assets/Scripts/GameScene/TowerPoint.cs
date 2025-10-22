using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerPoint : MonoBehaviour
{
    //  造塔点关联的对象
    private GameObject towerObj = null;
    //  造塔点当前的塔信息
    public TowerInfo nowTowerInfo = null;
    //  可以造的三个塔的ID
    public List<int> chooseIDs;



#region Lifecycle Methods/Event Functions
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    #endregion

    //-------------------------Other Methods-------------------------

    public void CreateTower(int id)
    {
        TowerInfo info = GameDataMgr.Instance.towerInfoList[id - 1];
        //  先判断能否创建的条件
        if(info.money > GameLevelMgr.Instance.player.money)
        {
            return;
        }


        //  足够钱时
        GameLevelMgr.Instance.player.AddMoney(-info.money);
        if(towerObj != null)
        {
            Destroy(towerObj);
            towerObj = null;
        }
        towerObj = Instantiate(Resources.Load<GameObject>(info.res), transform.position, Quaternion.identity);
        //  初始化塔的数据
        towerObj.GetComponent<TowerObject>().InitInfo(info);
        //  记录当前塔的数据
        nowTowerInfo = info;


        //  然后更新游戏界面中造塔点的信息
        if(nowTowerInfo.nextLev != 0)
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(this);
        }
        else
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(null);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        //  如果进化到最高级了就不显示图标,但感觉将图标替换成最高级会好一点
        if (nowTowerInfo != null && nowTowerInfo.nextLev == 0)
            return;
        UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(this);
    }

    private void OnTriggerExit(Collider other)
    {
        //  传空相当于离开,自己定的规则
        UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(null);
    }


}
