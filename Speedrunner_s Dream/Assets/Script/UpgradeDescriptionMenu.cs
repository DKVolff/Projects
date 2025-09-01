using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UpgradeDescriptionMenu : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DashBoots()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Dash Boots</color><br><size=80%>allows you to dash by pressing <color=yellow>l-shift</color>.";
    }

    public void BubbleShield()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Bubble Shield</color><br><size=80%>Shields you from one hit after fully charged.\r\ntakes a while to recharge.";
    }
    public void EnhancedSword()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Enhanced sword</color><size=80%><br>press <color=yellow>x</color> to attack, dealing damage and breaking blocks.<br>you can attack upwards by <color=yellow>holding up before pressing x</color><br><size=80%>Deals <color=yellow>+1</color> damage to enemies.<br>attacks <color=yellow>destroys</color> some enemy projectiles.\"<br><size=80%>automatically charges a projectile that can be fired when you attack.\r\nprojectile deal less damage than the melee hit.";
    }
    public void ExtraExtraJump()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Golden Feather</color><br><size=80%>allows you to jump twice in the air.\r\n";
    }
    public void ExtraJump()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Jump Feather</color><br><size=80%>allows you to jump once in the air.\r\n";
    }
    public void HeavyRock()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Heavy rock</color><br><size=80%>press <color=yellow>down</color> to fall faster and bounce on <color=yellow>enemies</color> and <color=yellow>bumpers</color>.\r\nbouncing on <color=yellow>enemies</color> deals damage to it.\r\n";
    }
    public void PowerGloves()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Power Gloves</color><br><size=80%>press <color=yellow>X</color> nearby a block to pick it up.\r\nPress <color=yellow>X</color> while holding a block to throw it.\r\nblocks can <color=yellow>break</color> other blocks.";
    }
    public void GripGloves()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Grip Gloves</color><br><size=80%>Increases attack speed by 35%.<br>press <color=yellow>X</color> nearby a block to pick it up.\r\nPress <color=yellow>X</color> while holding a block to throw it.\r\nblocks can <color=yellow>break</color> other blocks.";
    }
    public void SacredSword()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Sacred Sword</color><size=80%><br>press <color=yellow>x</color> to attack, dealing damage and breaking blocks.<br>you can attack upwards by <color=yellow>holding up before pressing x</color><br>Deals <color=yellow>+1</color> damage to enemies.<br>attacks <color=yellow>destroys</color> some enemy projectiles.";
    }
    public void StarBlessing()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Star blessing</color><br><size=80%>by jumping against a wall and pressing <color=yellow>space</color> while in mid air, you can perform a <color=yellow>wall jump.<br>wall jumps recharge mid-air jumps.";
    }
    public void SteelSword()
    {
        this.GetComponent<TextMeshProUGUI>().text = "<color=green>-Steel sword</color><br><size=80%>press <color=yellow>x</color> to attack, dealing damage and breaking blocks.<br>you can attack upwards by <color=yellow>holding up before pressing x</color>.";
    }
}
