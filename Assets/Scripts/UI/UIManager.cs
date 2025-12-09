using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UIManager
{
    //  单例模式,字典存储面板
    private static UIManager instance = new UIManager();
    public static UIManager Instance => instance;
    private Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();

    //  获得唯一的Canvas位置,用于设置面板父对象
    private Transform canvasTrans;

    //  
    private string[] searchPaths = new string[]
    {
        "UI/",
        "UI/Version2/"
    };

    GameObject prefab;

    private UIManager()
    {
        GameObject canvas = GameObject.Instantiate(Resources.Load<GameObject>("UI/Canvas"));
        canvasTrans = canvas.GetComponent<Transform>();
        //  过场景不删除,一直都是同一个canvas
        //  下面的子类也会保留的,所以得用其他方法删掉界面UI
        //  但感觉为什么要保留canvas呢?进入新场景再创一个就好了
        GameObject.DontDestroyOnLoad(canvas);
    }

    //  显示面板
    public T ShowPanel<T>(UnityAction callback = null) where T:BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            return panelDic[panelName] as T;
        }

        foreach(var s in searchPaths)
        {
            prefab = Resources.Load<GameObject>(s + panelName);
            if(prefab != null)
            {
                break;
            }
        }

        if(prefab != null)
        {
            //  实例化,获取面板脚本
            GameObject panelObj = GameObject.Instantiate(prefab);
            panelObj.transform.SetParent(canvasTrans, false);
            T panel = panelObj.GetComponent<T>();
            //  存入字典,显示面板
            panelDic.Add(panelName, panel);
            //Debug.Log("这是:" + panelName);
            panel.ShowMe(callback);
            return panel;
        }
        else
        {
            Debug.Log("没找到面板:" + panelName);
            return null;
        }
    }

    //  隐藏面板
    public void HideMe<T>(bool isFade = true) where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            //  根据是否需要淡化效果来选择删除方式
            if (isFade)
            {
                panelDic[panelName].HideMe(() =>
                {
                    GameObject.Destroy(panelDic[panelName].gameObject);
                    panelDic.Remove(panelName);
                });
            }
            else
            {
                GameObject.Destroy(panelDic[panelName].gameObject);
                panelDic.Remove(panelName);
            }
        }
    }

    //  获得面板
    public T GetPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            return panelDic[panelName] as T;
        }
        else
        {
            return null;
        }
    }
}
