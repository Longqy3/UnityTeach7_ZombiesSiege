using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    //  摄像机要看向的目标对象
    public Transform target;
    //  摄像机相对目标对象在xyz上的偏移位置
    //  z自己手动设置为负数
    public Vector3 offsetPos;
    //  看向位置的y偏移值
    public float bodyHeight;

    //  移动和旋转速度
    public float moveSpeed;
    public float rotationSpeed;
    private Vector3 targetPos;
    private Quaternion targetRotation;
    //  限制x轴旋转,需要用到一个变量,直接绑脚本好一点
    [SerializeField]
    private PlayerObject player;
    //  存原始的rotation
    private Quaternion cameraRo;



    void LateUpdate()
    {
        if (GameLevelMgr.Instance.isPaused)
            return;

        if (target == null)
            return;
        //  位置偏移
        //  通过手动设置偏移量,三个坐标轴分别移动,得出最终偏移位置,然后插值运算
        targetPos = target.position + target.forward * offsetPos.z;
        targetPos += target.up * offsetPos.y;
        targetPos += target.right;
        transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);

        //  要垂直和水平轴都加完合并再偏移
        //  水平
        targetRotation = Quaternion.LookRotation(target.position + Vector3.up * bodyHeight - targetPos);
        //  垂直
        float virRotate = -player.currentRotation  - 15;
        Quaternion offsetRotation = Quaternion.Euler(virRotate, 0f, 0f);
        Quaternion finalRotation = targetRotation * offsetRotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, finalRotation, rotationSpeed * Time.deltaTime);
    }



    /// <summary>
    /// 设置跟随目标
    /// </summary>
    /// <param name="player"></param>
    public void SetTarget(Transform player)
    {
        target = player;
    }

    public void SetPlayer(PlayerObject playerObject)
    {
        player = playerObject;
    }
}
