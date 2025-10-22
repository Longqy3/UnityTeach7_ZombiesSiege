using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float lifeTime = 0.1f;

    #region Lifecycle Methods/Event Functions
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        
    }
#endregion

//-------------------------Other Methods-------------------------



}
