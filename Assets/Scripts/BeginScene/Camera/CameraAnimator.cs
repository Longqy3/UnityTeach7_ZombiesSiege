using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CameraAnimator : MonoBehaviour
{
    private Animator animator;

    private UnityAction overAciton;
    void Start()
    {
        animator = GetComponent<Animator>();

    }

    //  左转
    //  这里的写法是根据外部传入个委托来判断执行哪个事件的,感觉有点复杂了 
    public void TurnLeft(UnityAction action)
    {
        animator.SetTrigger("Left");
        overAciton = action;
    }

    //  右转
    public void TurnRight(UnityAction action)
    {
        animator.SetTrigger("Right");
        overAciton = action;
    }

    //  动画播放完执行的事件
    //  这里由于会有不同情况,所以封装给外部调用
    public void PlayerOver()
    {
        overAciton?.Invoke();
        overAciton = null;
    }
}
