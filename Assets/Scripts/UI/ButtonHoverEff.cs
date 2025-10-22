using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverEff : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private float hoverWidth = 700;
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
    private float duration = 0.1f;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        oriWAndH = rect.sizeDelta;
        oriFontSize = text.fontSize;
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        rect.sizeDelta = new Vector2(hoverWidth, hoverHeight);
        text.fontSize = fontSize;
        runningCoroutine = StartCoroutine(AnimateTransform(new Vector2(hoverWidth, hoverHeight)));
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        rect.sizeDelta = oriWAndH;
        text.fontSize = oriFontSize;
        runningCoroutine = StartCoroutine(AnimateTransform(oriWAndH));
    }

    //  协程方法
    private IEnumerator AnimateTransform(Vector2 target)
    {
        float nowTime = 0f;
        while(nowTime < duration)
        {
            rect.sizeDelta = Vector2.Lerp(oriWAndH, target, nowTime / duration);
            nowTime += Time.deltaTime;
            yield return null;
        }
        //  动画结束后确保 最终尺寸为目标值
        rect.sizeDelta = target;
    }
}
