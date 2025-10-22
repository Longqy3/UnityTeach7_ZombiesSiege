using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterPoint : MonoBehaviour
{
    [Tooltip("怪物有多少波")]
    public int maxWave;
    [Tooltip("一波有多少只")]
    public int monsterNumOneWave;
    //  怪物ID, 方便创建不同的怪物
    public List<int> monsterIDs;
    [Tooltip("单只怪物创建间隔时间")]
    public float createOffsetTime;
    [Tooltip("波与波之间的间隔时间")]
    public int delayTime;
    [Tooltip("该出怪点开始出怪的时间")]
    public float appearsTime;
    [Tooltip("路径提示持续时间")]
    public float pathDuration;

    //  是否已经出怪
    private bool isAppears;

    private int nowNum;
    //  记录当前单波要创建什么ID的怪物, 这里是一波中怪物的类型是只有一种的
    private int nowID;


    [Header("路径显示设置")]
    public PathVisualizer pathVisualizer;
    public Transform pointPos;           // 出怪点对象
    public Transform endPoint;           // 终点对象
    public float pathDisplayTime = 5.0f; // 路径显示的时长


    private void Awake()
    {
        GameObject path = Instantiate(Resources.Load<GameObject>("MonsterPoint/Path"));
        pathVisualizer = path.GetComponent<PathVisualizer>();
        pointPos = transform;
        endPoint = MainTowerObject.Instance.transform;
    }

    void Start()
    {
        //  添加管理器的出怪点
        GameLevelMgr.Instance.AddMosterPoint(this);
        //  更新最大波数UI
        GameLevelMgr.Instance.UpdateMaxNum(maxWave);
        //  第一波设置延迟
        Invoke("CreateWave", appearsTime);
        //  出怪点提示路线
        StartCoroutine(CorShowPath(pathDuration, appearsTime - pathDuration));
    }

    //  协程延迟出怪点
    private IEnumerator CorShowPath(float pathDuration, float trueTime)
    {
        yield return new WaitForSeconds(trueTime);
        ShowPath(pathDuration, trueTime);
    }


    //  提示下一波怪物路线
    public void ShowPath(float duration, float appearsTime)
    {
        if (pathVisualizer != null && pointPos != null && endPoint != null)
        {
            pathVisualizer.ShowBlinkingPath(pointPos.position, endPoint.position, duration, appearsTime);
        }
    }


    //  出怪点是否出怪结束
    public bool CheckOver()
    {
        return nowNum == 0 && maxWave == 0;
    }


    //  创建一波的怪物
    private void CreateWave()
    {
        if(maxWave > 0)
        {
            //  当前怪物种类ID
            nowID = monsterIDs[Random.Range(0, monsterIDs.Count)];
            //  当前波怪物的数量
            nowNum = monsterNumOneWave;
            --maxWave;
            //  创建怪物
            CreateMonster();

            //  更新剩余波数UI
            GameLevelMgr.Instance.ChangeNowWaveNum();
        }
    }


    //  创建怪物
    private void CreateMonster()
    {
        MonsterInfo info = GameDataMgr.Instance.monsterInfoList[nowID - 1];
        GameObject obj = Instantiate(Resources.Load<GameObject>(info.res), transform.position, Quaternion.identity);
        //  为预设体添加怪物脚本,但我怎么记得在其他地方加了
        MonsterObject monsterObj = obj.AddComponent<MonsterObject>();
        //  初始化:状态机, 旋转速度, 移动速度, 血量
        monsterObj.InitInfo(info);
        --nowNum;

        //  对怪物数量进行计数
        //GameLevelMgr.Instance.ChangeMonsterNum(1);
        GameLevelMgr.Instance.AddMonster(monsterObj);

        if(nowNum == 0)
        {
            //  这里把判断波数是否还有放在外面了,放里面会每波都出多一个的

            //  感觉不太对,方法都没有跳出去,maxWave应该不会被减
            //  会被减的,Invoke是异步执行
            Invoke("CreateWave", delayTime);
        }
        else
        {
            //  怎么用递归创建的,感觉要么协程要么循环计时会不会好点?
            //  创建怪物的可以考虑用对象池
            Invoke("CreateMonster", createOffsetTime);
        }
    }

}
