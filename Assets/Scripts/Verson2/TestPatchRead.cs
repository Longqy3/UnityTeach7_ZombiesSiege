using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPatchRead : MonoBehaviour
{



    // 1. 定义一个变量用来接收那个数据文件
    public GamePatchConfig configFile;

    void Start()
    {
        // 2. 检查文件是否拖进来了
        if (configFile == null)
        {
            Debug.LogError("兄弟，记得把配置文件拖进Inspector里！");
            return;
        }

        Debug.Log($"读取成功！总共有 {configFile.allVersions.Count} 个版本记录");

        // 3. 遍历读取所有数据
        foreach (var version in configFile.allVersions)
        {
            Debug.Log($"<color=yellow>=== 版本: {version.versionNum} ({version.updateDate}) ===</color>");

            // 4. 读取该版本下的每一条更新内容
            foreach (var feature in version.features)
            {
                Debug.Log($"   [更新点]: {feature}");
            }
        }
    }


}
