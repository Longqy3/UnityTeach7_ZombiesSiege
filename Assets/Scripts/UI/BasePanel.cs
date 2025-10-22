using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
    //  控制透明度
    //[SerializeField]
    private CanvasGroup canvasGroup;
    private float alphaSpeed = 10;
    private bool isShow;
    //  隐藏后执行的逻辑
    private UnityAction hideCallBack = null;
    //  显示后执行的逻辑
    private UnityAction showCallBack = null;




    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    protected virtual void Start()
    {
        Init();
    }

    protected virtual void Update()
    {
        //  控制透明度逻辑,达到淡入淡出效果
        if(isShow && canvasGroup.alpha != 1)
        {
            canvasGroup.alpha += Time.deltaTime * alphaSpeed;
            if (canvasGroup.alpha >= 1)
            {
                canvasGroup.alpha = 1;
                showCallBack?.Invoke();
            }
        }
        else if(!isShow && canvasGroup.alpha != 0)
        {
            canvasGroup.alpha -= Time.deltaTime * alphaSpeed;
            if (canvasGroup.alpha <= 0)
            {
                canvasGroup.alpha = 0;
                hideCallBack?.Invoke();
            }
        }
    }

    public abstract void Init();

    public virtual void ShowMe(UnityAction callback = null)
    {
        canvasGroup.alpha = 0;
        isShow = true;
        showCallBack = callback;
    }

    public virtual void HideMe(UnityAction callback)
    {
        canvasGroup.alpha = 1;
        isShow = false;
        hideCallBack = callback;
    }
}
