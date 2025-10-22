using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainTowerObject : MonoBehaviour
{
    private int hp;
    private int maxHp;
    private bool isDead;

    //  给外部获取主塔信息
    private static MainTowerObject instance;
    public static MainTowerObject Instance => instance;

    private void Awake()
    {
        instance = this;
    }

    //  过场景时销毁单例

    private void OnDestroy()
    {
        instance = null;
    }







    /// <summary>
    /// 核心受伤方法
    /// </summary>
    /// <param name="dmg"></param>
    //  受伤逻辑
    public void Wound(int dmg)
    {
        if (isDead)
            return;
        hp -= dmg;
        UpdateHp(hp, maxHp);
        if (hp <= 0)
        {
            hp = 0;
            isDead = true;
            //  游戏结束逻辑
            GameOverPanel panel = UIManager.Instance.ShowPanel<GameOverPanel>( () =>
            {
                Time.timeScale = 0f;
            });
            //  这里获取金币的逻辑是游戏内获得造塔钱的一半
            panel.InitInfo((int)(GameLevelMgr.Instance.player.money * 0.5), false);
        }
    }

    /// <summary>
    /// 更新核心血量
    /// </summary>
    /// <param name="hp"></param>
    /// <param name="maxHp"></param>
    public void UpdateHp(int hp, int maxHp)
    {
        this.hp = hp;
        this.maxHp = maxHp;

        //  更新UI
        UIManager.Instance.GetPanel<GamePanel>().UpdateTowerHp(hp, maxHp);
    }
}
