using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionTest : MonoBehaviour
{

    /*
    stores all the actions the player would use
    depending on the button pressed is what action will take 
    place. button is will be named and that is what 
    */
    // placment for a action script 
    public int dmg = 10; 
    public int heal = 25; 
    public void ActionPunch(Unit enemy){
        enemy.curHealth -= dmg; 
        return; 
    }
    public void ActionHeal(Unit player){
        player.curHealth += heal;
        if(player.curHealth > player.Health)
            player.curHealth = player.Health; 
    }
    public void ActionSomething(Unit enemy){}

}
