using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerObject : MonoBehaviour
{
    //  头部坐标,用于旋转指向目标
    public Transform head;
    //  开火点,释放攻击特效
    public Transform gunPoint;
    private float roundSpeed = 20;
    //  炮台关联的数据
    private TowerInfo info;

    //  当前单体攻击的目标
    private MonsterObject targetObj;
    //  群体攻击目标
    private List<MonsterObject> targetObjs;

    //  计时,判断攻击间隔时间
    private float nowTime;
    //  记录怪物位置
    private Vector3 monsterPos;

    #region Lifecycle Methods/Event Functions
    private void Start()
    {
        //InitInfo(GameDataMgr.Instance.towerInfoList[0]);
    }

    void Update()
    {
        //  单体攻击
        if (info.atkType == 1)
        {
            //  炮塔没有目标,或目标死亡,或目标超过攻击范围时就转换目标
            if (targetObj == null || 
                targetObj.isDead || 
                Vector3.Distance(transform.position, targetObj.transform.position) > info.atkRange)
            {
                targetObj = GameLevelMgr.Instance.FindMonster(transform.position, info.atkRange);
            }
            //  如果没找到目标就不攻击
            if (targetObj == null)
                return;


            //  获取目标怪物的位置,改y轴是为了炮塔头的y轴角度不因目标改变
            monsterPos = targetObj.transform.position;
            monsterPos.y = head.position.y;
            //  炮塔转向
            head.rotation = Quaternion.Slerp(head.rotation, Quaternion.LookRotation(monsterPos - head.position), roundSpeed * Time.deltaTime);

            //Debug.Log(Vector3.Angle(head.forward, monsterPos - head.position));
            //  当夹角满足条件,且满足攻击间隔时间才攻击
            if (Vector3.Angle(head.forward, monsterPos - head.position) < 5 &&
                Time.time - nowTime >= info.offsetTime)
            {
                //  让目标受伤
                targetObj.Wound(info.atk);
                //  播放音效
                GameDataMgr.Instance.PlayerSound("Music/Tower");
                //  创建开火特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(info.eff), gunPoint.position, gunPoint.rotation);
                //  延迟移除特效
                Destroy(effObj, 0.3f);
                //  记录开火时间
                nowTime = Time.time;
                //Debug.Log(nowTime);
            }
        }
        //  群体攻击,这里只有两种攻击模式
        else
        {
            targetObjs = GameLevelMgr.Instance.FindMonsters(transform.position, info.atkRange);
            if (targetObjs.Count > 0 && Time.time - nowTime >= info.offsetTime)
            {
                //  创建开火特效,感觉放在敌人身上好一点?
                GameObject effObj = Instantiate(Resources.Load<GameObject>(info.eff), gunPoint.position, gunPoint.rotation);
                //  延迟移除特效
                Destroy(effObj, 0.2f);

                //  让敌人受伤
                for(int i = 0; i < targetObjs.Count; i++)
                {
                    targetObjs[i].Wound(info.atk);
                }

                //  记录开火时间
                nowTime = Time.time;
            }
        }
    }
#endregion

//-------------------------Other Methods-------------------------

    public void InitInfo(TowerInfo info)
    {
        this.info = info;
    }

}
