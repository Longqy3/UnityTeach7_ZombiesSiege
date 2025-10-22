using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverPanel : BasePanel
{
    public TextMeshProUGUI txtWin;
    public TextMeshProUGUI txtInfo;
    public Text txtMoney;
    public Button btnSure;

    //-------------------------Other Methods-------------------------
    public override void Init()
    {
        GameLevelMgr.Instance.PauseGame();
        btnSure.onClick.AddListener(() =>
        {
            GameLevelMgr.Instance.ResumeGame();
            Time.timeScale = 1f;
            UIManager.Instance.HideMe<GameOverPanel>();
            UIManager.Instance.HideMe<GamePanel>();
            //  清空数据,防止同一次启动游戏的下一次开始游戏时数据混乱
            GameLevelMgr.Instance.ClearInfo();
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Confined;
            //  切换场景
            SceneManager.LoadScene("BeginScene");
        });
    }

    public void InitInfo(int money, bool isWin)
    {
        txtWin.text = isWin ? "通过" : "失败";
        txtInfo.text = isWin ? "获得胜利奖励" : "获得失败奖励";
        txtMoney.text = "￥ " + money;

        //  保存数据
        GameDataMgr.Instance.playerData.haveMoney += money;
        GameDataMgr.Instance.SavePlayerData();
    }
}
