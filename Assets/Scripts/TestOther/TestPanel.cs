using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TestPanel : MonoBehaviour
{

    #region Lifecycle Methods/Event Functions

    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.P))
        //{
        //    UIManager.Instance.ShowPanel<GameSettingPanel>();
        //}

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (GameLevelMgr.Instance.isPaused)
                GameLevelMgr.Instance.ResumeGame();
            else
                GameLevelMgr.Instance.PauseGame();
        }
    }

    #endregion


    //-------------------------Other Methods-------------------------


}
