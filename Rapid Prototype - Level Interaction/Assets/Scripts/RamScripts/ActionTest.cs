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
    public int dmg = 25; 
    public int heal = 15; 
    public void ActionPunch(Unit enemy){
        enemy.curHealth -= dmg; 
        return; 
    }
    public void ActionHeal(Unit player){
        player.curHealth += heal;
        if(player.curHealth > player.Health)
            player.curHealth = player.Health; 
        return; 
    }
    public void MutliHitAction(Unit enemy){
        for(int i = 0 ; i < 3; i++)
            enemy.curHealth -= dmg/3; 
        return ;
    }
    public void PoisonAction(Unit enemy){
        enemy.debuff = "poison";
        return; 
    }

}
