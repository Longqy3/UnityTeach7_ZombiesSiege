using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance => instance;

    //  总时间
    private float sceneStartTime;
    //  进入游戏场景的时间
    public float TimeInScene { get; private set; }



#region Lifecycle Methods/Event Functions


    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        sceneStartTime = Time.time;
    }

    void Update()
    {
        TimeInScene = Time.time - sceneStartTime;
    }

#endregion


//-------------------------Other Methods-------------------------



}
