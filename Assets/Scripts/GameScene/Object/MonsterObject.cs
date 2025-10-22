using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MonsterObject : MonoBehaviour
{
    //  动画
    private Animator animator;
    //  寻路组件
    private NavMeshAgent agent;
    //  基础的不变的数据
    private MonsterInfo monsterInfo;
    //  当前血量
    private int hp;
    //  死亡标识
    public bool isDead;
    //  上一次攻击的时间
    private float frontTime;


    void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        //  测试
        //monsterInfo = GameDataMgr.Instance.monsterInfoList[0];
    }

    void Update()
    {
        if (GameLevelMgr.Instance.isPaused)
            return;
        if (isDead)
            return;
        //  检测什么时候停下来
        animator.SetBool("Run", agent.velocity != Vector3.zero);
        //  攻击判定
        if(Vector3.Distance(transform.position, MainTowerObject.Instance.transform.position) < 5
            && Time.time - frontTime > monsterInfo.atkOffset)
        {
            //  用这种方式处理间隔判断的,以前学过的是用清零方式
            frontTime = Time.time;
            animator.SetTrigger("Atk");
        }
    }




    //  攻击检测
    public void AtkEvent()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.forward + transform.up, 1,
                                1 << LayerMask.NameToLayer("MainTower"));
        //  播放音效
        GameDataMgr.Instance.PlayerSound("Music/Eat");
        foreach (var c in colliders)
        {
            if(MainTowerObject.Instance.gameObject == c.gameObject)
            {
                MainTowerObject.Instance.Wound(monsterInfo.atk);
                //Debug.Log("碰撞检测");
            }
            //else
            //{
            //    //Debug.Log("碰撞检测失败");
            //}
        }
        //Debug.Log("发出攻击");
    }

    //  出生后移动
    public void BornOver()
    {
        agent.SetDestination(MainTowerObject.Instance.transform.position);
        //  播放移动动画
        animator.SetBool("Run", true);
    }

    //  死亡动画事件
    public void DeadEvent()
    {
        //  对场景上的怪物数量计数
        //GameLevelMgr.Instance.ChangeMonsterNum(-1);
        GameLevelMgr.Instance.RemoveMoster(this);
            
        //  播完动画后消除对象
        Destroy(gameObject);

        //  在单个怪物对象上进行胜利判断
        //  怪物死亡后检查是否胜利
        if (GameLevelMgr.Instance.CheckOver())
        {
            GameLevelMgr.Instance.PauseGame();
            GameOverPanel panel = UIManager.Instance.ShowPanel<GameOverPanel>(() =>
            {
                Time.timeScale = 0f;
            });
            panel.InitInfo(GameLevelMgr.Instance.player.money, true);
        }
    }

    //  死亡
    public void Dead()
    {
        isDead = true;
        //  停止移动
        //agent.isStopped = true;
        //  用这个更直接一点
        agent.enabled = false;
        //  播放死亡动画
        animator.SetBool("Dead", true);
        //  播放音效
        GameDataMgr.Instance.PlayerSound("Music/dead");
        //  加钱
        GameLevelMgr.Instance.player.AddMoney(200);
    }

    //  受伤
    public void Wound(int dmg)
    {
        if (isDead)
            return;

        hp -= dmg;
        //  动画
        animator.SetTrigger("Wound");
        //  播放音效
        GameDataMgr.Instance.PlayerSound("Music/Wound");
        if(hp < 0)
        {
            Dead();
        }
        //  这里可能可以删
        else
        {
            //  播放音效
        }
    }

    //  初始化
    public void InitInfo(MonsterInfo info)
    {
        monsterInfo = info;
        //  加载状态机
        animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(monsterInfo.animator);
        //  当前血量
        hp = monsterInfo.hp;
        //  速度初始化
        agent.speed = agent.acceleration = monsterInfo.moveSpeed;
        //  旋转速度
        agent.angularSpeed = monsterInfo.roundSpeed;
    }
}
