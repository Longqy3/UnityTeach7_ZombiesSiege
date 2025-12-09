using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverEff : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private float hoverWidth = 620;
    private float hoverHeight = 150;

    //  用来存按钮原来的大小
    private Vector2 oriWAndH;
    private RectTransform rect;

    //  字体
    public Text text;
    private int fontSize = 70;
    private int oriFontSize;

    //  用协程来实现动画过渡效果
    private Coroutine runningCoroutine;
    private float duration = 0.15f;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        oriWAndH = rect.sizeDelta;
        oriFontSize = text.fontSize;
    }

    //  鼠标进入UI
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        //  判断当前有没有启动的协程, 先停掉, 但是感觉不停的效果还好一点?
        if(runningCoroutine != null)
            StopCoroutine(runningCoroutine);
        runningCoroutine = StartCoroutine(AnimateTransform(rect.sizeDelta, new Vector2(hoverWidth, hoverHeight), fontSize));
    }

    //  鼠标离开UI
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        if (runningCoroutine != null)
            StopCoroutine(runningCoroutine);
        StartCoroutine(AnimateTransform(rect.sizeDelta, oriWAndH, oriFontSize));
    }

    //  协程实现动画效果
    private IEnumerator AnimateTransform(Vector2 nowRect, Vector2 target, int fontSize)
    {
        float nowTime = 0f;
        while(nowTime < duration)
        {
            //  大小与字体都是用当前的转到传入参数的大小
            rect.sizeDelta = Vector2.Lerp(nowRect, target, nowTime / duration);
            text.fontSize = (int)Mathf.Lerp(text.fontSize, fontSize, nowTime / duration);
            nowTime += Time.deltaTime;
            yield return null;
        }
        //  动画结束后确保最终尺寸为目标值, 防止溢出一点点
        rect.sizeDelta = target;
        text.fontSize = fontSize;
    }
}
