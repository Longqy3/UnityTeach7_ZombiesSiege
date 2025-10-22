using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerBtn : MonoBehaviour
{
    public Image imgPic;
    public TextMeshProUGUI txtTip;
    public TextMeshProUGUI txtMoney;

    /// <summary>
    /// 初始化按钮信息
    /// </summary>
    /// <param name="id">塔的id</param>
    /// <param name="inputStr"></param>
    public void InitInfo(int id, string inputStr)
    {
        TowerInfo info = GameDataMgr.Instance.towerInfoList[id - 1];
        imgPic.sprite = Resources.Load<Sprite>(info.imgRes);
        txtMoney.text = info.money.ToString() + "金币";
        txtTip.text = inputStr;
        //  显示金钱不足的,但感觉没必要,不如改成红色字体
        //if(info.money > GameLevelMgr.Instance.player.money)
        //{
        //    txtMoney.text = "金钱不足";
        //}
    }
}
