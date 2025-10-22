using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData 
{
    //  拥有的钱
    public int haveMoney = 300;
    //  已解锁的角色,用List存角色的id,这个有点新奇
    public List<int> buyHero = new List<int>();
}
