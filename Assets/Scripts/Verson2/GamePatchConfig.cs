using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPatchConfig", menuName = "GamaData/Patch Config")]
public class GamePatchConfig  : ScriptableObject
{
    [System.Serializable]
    public class VersionInfo
    {
        public string versionNum;
        public string updateDate;

        [TextArea(3, 10)]
        public List<string> features;
    }

    public List<VersionInfo> allVersions;
}
