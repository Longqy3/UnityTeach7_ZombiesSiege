using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EWeaponType
{
    Knife,
    Handgun,
    Fire,
    Rifle
}

public class PlayerObject : MonoBehaviour
{
    //  1.属性初始化
    //  2.移动,动作
    //  3.攻击动作的不同处理
    //  4.血量更新,钱变化的逻辑


    public int atk;
    public int money;
    private float roundSpeed = 80;
    private Animator animator;

    //  用协程实现蹲下动画的平滑过渡
    private Coroutine weightCoroutine;
    private float transformDuration = 0.2f;

    //  获取动画锁的状态
    private bool isLocked;

    //  持枪对象才有的开火点
    public Transform gunPoint;

    //  鼠标状态,标识鼠标是否锁定在Game窗口,用在调试以及设置窗口
    private bool isCursorLocked = false;

    //  头部坐标,用来控制人物与头的上下转动
    public Transform head;
    private float minAngle = -20f;
    private float maxAngle = -5f;
    //  当前垂直方向旋转角度变量
    [HideInInspector]
    public float currentRotation;
    private Quaternion localRo;

    public EWeaponType weaponType;



    private void Awake()
    {
        animator = GetComponent<Animator>();
        //  测试
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    private void Start()
    {
        localRo = head.localRotation;
        LockCursor();
    }

    void Update()
    {
        if (GameLevelMgr.Instance.isPaused)
            return;

        ////  按Esc解锁鼠标,主要用于打包后的,编辑下Unity自带Esc解除聚焦
        //if (Input.GetKeyDown(KeyCode.Escape))
        //{
        //    UnLockCursor();
        //}
        
        //  移动与旋转,都是依靠动画移动的,因为动画本身是会产生位移的
        animator.SetFloat("VSpeed", Input.GetAxis("Vertical"));
        animator.SetFloat("HSpeed", Input.GetAxis("Horizontal"));
        

        //  蹲下功能,但好像没什么用?用协程实现过渡
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            //animator.SetLayerWeight(1, 1);
            SetLayerWeightSmooth(1f);
        }
        else if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            //animator.SetLayerWeight(1, 0);
            SetLayerWeightSmooth(0f);
        }

        isLocked = animator.GetBool("isActionLocked");
        //  翻滚
        if (Input.GetKeyDown(KeyCode.Space) && !isLocked)
            animator.SetTrigger("Roll");

        //  开火
        if (Input.GetMouseButton(0) && !isLocked)
            animator.SetTrigger("Fire");

        //  奔跑
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetAxis("Vertical") > 0)
        {
            animator.SetBool("Sprint", true);
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            animator.SetBool("Sprint", false);
        }
    }

    private void LateUpdate()
    {
        if (GameLevelMgr.Instance.isPaused)
            return;

        if (isCursorLocked)
        {
            transform.Rotate(Vector3.up, Input.GetAxis("Mouse X") * Time.deltaTime * roundSpeed);
            currentRotation += Input.GetAxis("Mouse Y") * Time.deltaTime * roundSpeed;
            currentRotation = Mathf.Clamp(currentRotation, minAngle, maxAngle);
            Quaternion playerInput = Quaternion.Euler(0f, 0f, currentRotation);
            head.localRotation = playerInput;
        }
    }

    /// <summary>
    /// 当不聚焦在Game窗口时,Unity会自动调用并且变量会自动改变
    /// </summary>
    /// <param name="focus"></param>
    private void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
            LockCursor();
        }
        else
        {
            UnLockCursor();
        }
    }


    /// <summary>
    /// 鼠标锁定
    /// </summary>
    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isCursorLocked = true;
    }

    /// <summary>
    /// 鼠标解锁
    /// </summary>
    private void UnLockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isCursorLocked = false;
    }


    public void AddMoney(int money)
    {
        this.money += money;
        UpdateMoney();
    }

    public void UpdateMoney()
    {
        UIManager.Instance.GetPanel<GamePanel>().UpdateMoney(money);
    }


    /// <summary>
    /// 枪械的伤害判断逻辑
    /// </summary>
    private void ShootEvent()
    {
        //if (muzzleFlashPrefab != null)
        //{
        //    Instantiate(muzzleFlashPrefab, gunPoint.position, gunPoint.rotation);
        //    // 注意：枪口火焰特效Prefab本身应该带有一个脚本，让它在播放完毕后自动销毁。
        //}

        ////  可能需要改射线方向,变为自己的前面,不是枪前面,防止后坐力太大了射不到
        //RaycastHit[] hits = Physics.RaycastAll(new Ray(gunPoint.position,gunPoint.forward), 
        //                   1000, 1 << LayerMask.NameToLayer("Monster"));
        ////  播放音效
        //GameDataMgr.Instance.PlayerSound("Music/Gun");
        //foreach (var t in hits)
        //{
        //    //  怪物受伤逻辑
        //    MonsterObject monster = t.collider.gameObject.GetComponent<MonsterObject>();
        //    if (monster != null && !monster.isDead)
        //    {
        //        //  子弹击中特效
        //        GameObject obj = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.nowSelRole.hitEff));
        //        obj.transform.position = t.point;
        //        obj.transform.rotation = Quaternion.LookRotation(t.normal);
        //        monster.Wound(atk);
        //        //  只伤一个,防止贯穿
        //        break;
        //    }
        //}


        GameObject obj;
        switch (weaponType)
        {
            case EWeaponType.Handgun:
                GameDataMgr.Instance.PlayerSound("Music/Gun");
                break;
            case EWeaponType.Fire:

            break;
            case EWeaponType.Rifle:
                break;
            default:
                break;
        }
    }


    /// <summary>
    /// 小刀的伤害判断逻辑
    /// </summary>
    private void KnifeEvent()
    {
        Collider[] colliders =  Physics.OverlapSphere(transform.position + transform.forward + transform.up,
                              1, 1 << LayerMask.NameToLayer("Monster"));

        //  播放音效,但这是在动作结束的时候放的,感觉位置不合适
        GameDataMgr.Instance.PlayerSound("Music/knife");

        foreach(var t in colliders)
        {
            //  怪物受伤逻辑
            MonsterObject monster = t.gameObject.GetComponent<MonsterObject>();
            if (monster != null && !monster.isDead)
            {
                monster.Wound(atk);
                //  只伤一个,防止贯穿
                break;
            }
        }
    }

    private void SetLayerWeightSmooth(float targetWeight)
    {
        if (weightCoroutine != null)
            StopCoroutine(weightCoroutine);
        weightCoroutine = StartCoroutine(ChangeLayerWeight(targetWeight));
    }

    private IEnumerator ChangeLayerWeight(float targetWeight)
    {
        //  这里是只获得下蹲动画的,所以相当于只封装了这个动作的过渡动画方法
        float startWeight = animator.GetLayerWeight(1);
        float time = 0f;
        while(time < transformDuration)
        {
            time += Time.deltaTime;
            //  获取当前权重值
            float nowWeight = Mathf.Lerp(startWeight, targetWeight, time / transformDuration);
            animator.SetLayerWeight(1, nowWeight);
            yield return null;
        }
    }

    /// <summary>
    /// 初始化玩家属性,类型比较少
    /// </summary>
    /// <param name="atk"></param>
    /// <param name="money"></param>
    public void InitPlayerInfo(int atk, int money, int type)
    {
        this.atk = atk;
        this.money = money;
        weaponType = (EWeaponType)type;
        //  更新面板的金钱显示
        UpdateMoney();
    }
}
