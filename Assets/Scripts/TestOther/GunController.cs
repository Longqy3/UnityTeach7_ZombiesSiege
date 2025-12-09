using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;

public class GunController : MonoBehaviour
{
    [Header("核心组件引用")]
    [Tooltip("玩家的主摄像机，用于确定瞄准方向")]
    public Camera playerCamera;

    [Tooltip("枪口位置，所有视觉效果的起点")]
    public Transform muzzlePoint;

    [Header("射击参数")]
    [Tooltip("射击的最大距离")]
    public float maxDistance = 1000f;


    [Tooltip("子弹可以穿透的层级，比如敌人、可破坏物等")]
    public LayerMask hitLayers; 

    [Tooltip("射击之间的冷却时间")]
    private float nextFireTime_Handgun = 0.5f;
    private float nextFireTime_Rifle = 0.3f;
    //  总计数时间
    public float fireRate = 0f;

    public PlayerObject player;

    [Header("圆柱体属性")]
    [Tooltip("圆柱体的长度")]
    public float cylinderLength = 10f;
    [Tooltip("圆柱体的半径")]
    public float cylinderRadius = 2f;


    #region Lifecycle Methods/Event Functions

    private void Awake()
    {
        player = GetComponent<PlayerObject>();
        playerCamera = Camera.main;
    }


    void Update()
    {
        if (GameLevelMgr.Instance.isPaused)
            return;


        switch (player.weaponType)
        {
            case EWeaponType.Handgun:
                if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time >= fireRate)
                {
                    // 更新下一次可以开火的时间
                    fireRate = Time.time + nextFireTime_Handgun;
                    // 执行射击
                    Shoot();
                }
                break;
            case EWeaponType.Rifle:
            case EWeaponType.Fire:
                if (Input.GetKey(KeyCode.Mouse0) && Time.time >= fireRate)
                {
                    // 更新下一次可以开火的时间
                    fireRate = Time.time + nextFireTime_Rifle;
                    // 执行射击
                    Shoot();
                }
                break;
            default:
                break;
        }
        
    }

    #endregion


    //-------------------------Other Methods-------------------------

    void Shoot()
    {
        GameObject obj;
        //  伤害逻辑
        if (muzzlePoint != null)
        {
            switch (player.weaponType)
            {
                case EWeaponType.Handgun:
                case EWeaponType.Rifle:
                    //  1: 确定目标 (从摄像机中心发射逻辑射线)
                    Vector3 viewportCenter = new Vector3(0.55f, 0.5f, playerCamera.nearClipPlane);
                    Vector3 worldCenter = playerCamera.ViewportToWorldPoint(viewportCenter);
                    Ray logicRay = new Ray(playerCamera.transform.position, worldCenter - playerCamera.transform.position);
                    //Ray logicRay = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
                    RaycastHit hitInfo;
                    Vector3 targetPoint;

                    //  执行射线检测
                    if (Physics.Raycast(logicRay, out hitInfo, maxDistance, hitLayers))
                    {
                        //  如果射线击中了指定层级上的物体，目标点就是碰撞点
                        targetPoint = hitInfo.point;
                    }
                    else
                    {
                        //  如果射线没有击中任何东西，目标点就是射线的最大射程处
                        targetPoint = logicRay.origin + logicRay.direction * maxDistance;
                    }

                    //  击中逻辑, 但还是有点歪
                    if (hitInfo.collider != null)
                    {
                        MonsterObject monster = hitInfo.collider.gameObject.GetComponent<MonsterObject>();
                        if (monster != null && !monster.isDead)
                        {
                            //  子弹击中特效
                            obj = Instantiate(Resources.Load<GameObject>("Eff/Fire1"));
                            obj.transform.position = hitInfo.point;
                            obj.transform.rotation = Quaternion.LookRotation(hitInfo.normal);
                            monster.Wound(player.atk);
                            Destroy(obj, 1.2f);
                        }
                    }
                    break;
                case EWeaponType.Fire:
                    //  火焰特效
                    GameDataMgr.Instance.PlayerSound("Music/Flamethrower");
                    obj = Instantiate(Resources.Load<GameObject>("Eff/Fire2"), muzzlePoint.transform.position, muzzlePoint.transform.rotation);
                    Destroy(obj, 0.7f);

                    //  圆柱体伤害检测
                    Vector3 startPoint = muzzlePoint.position;
                    Vector3 endPoint = muzzlePoint.position + muzzlePoint.forward * cylinderLength;
                    Collider[] collidersInRange = Physics.OverlapCapsule(startPoint, endPoint, cylinderRadius);
                    foreach (var col in collidersInRange)
                    {
                        MonsterObject monster = col.gameObject.GetComponent<MonsterObject>();
                            if(monster != null && !monster.isDead)
                            {
                                monster.Wound(player.atk);
                            }
                    }
                    break;
                default:
                    break;
            }

            
        }
    }

    /// <summary>
    /// 在编辑器中绘制辅助线，方便调试
    /// </summary>
    void OnDrawGizmos()
    {
        if (playerCamera != null)
        {
            //  视觉上这样设置才是正确的,但是判断碰撞逻辑的时候用错误的那个又可以的,可能是Lateupdate方法中偏移摄像机的情况了,很奇怪
            Gizmos.color = Color.red;
            Vector3 viewportCenter = new Vector3(0.55f, 0.5f, playerCamera.nearClipPlane);
            Vector3 worldCenter = playerCamera.ViewportToWorldPoint(viewportCenter);
            Ray ray = new Ray(playerCamera.transform.position, worldCenter - playerCamera.transform.position);
            Gizmos.DrawRay(playerCamera.transform.position, ray.direction * maxDistance);

            //Ray gizmoRay = playerCamera.ScreenPointToRay(new Vector3(Screen.width, Screen.height / 2));
            //Gizmos.DrawRay(gizmoRay.origin, gizmoRay.direction * maxDistance);



            //  圆柱体可视化
            //Vector3 startPoint = muzzlePoint.position;
            //Vector3 endPoint = muzzlePoint.position + muzzlePoint.forward * cylinderLength;

            //// 绘制两个端点的球体，代表胶囊体的两个圆头
            //Gizmos.DrawWireSphere(startPoint, cylinderRadius);
            //Gizmos.DrawWireSphere(endPoint, cylinderRadius);

            //// 绘制四条连接线来形成圆柱的轮廓
            //Vector3 right = muzzlePoint.right * cylinderRadius;
            //Vector3 up = muzzlePoint.up * cylinderRadius;

            //// 右侧和左侧的连接线
            //Gizmos.DrawLine(startPoint + right, endPoint + right);
            //Gizmos.DrawLine(startPoint - right, endPoint - right);

            //// 顶部和底部的连接线
            //Gizmos.DrawLine(startPoint + up, endPoint + up);
            //Gizmos.DrawLine(startPoint - up, endPoint - up);
        }
    }
}
