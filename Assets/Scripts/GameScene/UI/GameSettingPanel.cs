using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSettingPanel : BasePanel
{

    public Button BtnSetting;
    public Button BtnCtn;
    public Button BtnBackMain;

    #region Lifecycle Methods/Event Functions

    //  GamePanel是怎么没继承的情况下alpha又直接为1的?很奇怪

    #endregion


    //-------------------------Other Methods-------------------------

    public override void Init()
    {
        BtnSetting.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            UIManager.Instance.ShowPanel<SettingPanel>(() =>
            {
                Time.timeScale = 0;
            });
        });

        BtnCtn.onClick.AddListener(() =>
        {
            UIManager.Instance.HideMe<GameSettingPanel>();
            GameLevelMgr.Instance.ResumeGame();
        });

        BtnBackMain.onClick.AddListener(() =>
        {
            GameLevelMgr.Instance.ResumeGame();
            GameLevelMgr.Instance.ClearInfo();
            UIManager.Instance.HideMe<GameSettingPanel>();
            UIManager.Instance.HideMe<GamePanel>();
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Confined;
            SceneManager.LoadScene("BeginScene");
        });
    }

}
