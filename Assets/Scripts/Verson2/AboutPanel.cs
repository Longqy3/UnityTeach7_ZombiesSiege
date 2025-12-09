using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AboutPanel : BasePanel
{
    public Button btnClose;
    public ScrollRect svContent;
    public TextMeshProUGUI contentTxt;
    public ScrollRect svVersion;
    public GamePatchConfig configVs;

    [Header("按钮预设体")]
    public GameObject vsButon;

    protected override void Awake()
    {
        base.Awake();

        btnClose.onClick.AddListener(() =>
        {
            UIManager.Instance.HideMe<AboutPanel>();
        });
    }

    //-------------------------Other Methods-------------------------
    public override void Init()
    {
        if (configVs == null || configVs.allVersions.Count == 0) return;

        for (int i = 0; i < configVs.allVersions.Count; i++)
        {
            GameObject btnObj = Instantiate(vsButon, svVersion.content);
            btnObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(i * 350, 0);
            BtnTMP tmp = btnObj.GetComponent<BtnTMP>();
            tmp.btnTMP.text = configVs.allVersions[i].versionNum;
            var data = configVs.allVersions[i];
            btnObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                //  更改内容
                ChangeTxt(data);
            });
        }

        //  默认展示最新的版本内容
        ChangeTxt(configVs.allVersions[0]);
    }

    public void ChangeTxt(GamePatchConfig.VersionInfo info)
    {
        //  用SB拼接字符串能省点性能, 虽然好像这里拼接起来也没多长, 效果不明显
        StringBuilder content = new StringBuilder();
        content.Append($"<align=\"center\"><size=70>更新日期:{info.updateDate}</size></align>\n");
        foreach(var s in info.features)
        {
            content.Append(s + "\n");
        }
        contentTxt.text = content.ToString();


        //  强制刷新布局, 什么乱七八糟的bug, 不理解
        LayoutRebuilder.ForceRebuildLayoutImmediate(contentTxt.rectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(svContent.content);
        svContent.verticalNormalizedPosition = 1f;
    }


}
