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
    public int dmg ; 
    public int heal;

    void Start(){
        dmg = 7; 
        heal = 8; 
    } 
    public void ActionPunch(NpcUnit enemy){
        enemy.curHealth -= dmg; 
    }
    public void ActionHeal(PlayerUnit player){
        player.curHealth += heal;
        if(player.curHealth > player.Health)
            player.curHealth = player.Health; 
    }
    public void MutliHitAction(NpcUnit enemy){
        for(int i = 0 ; i < 3; i++)
            enemy.curHealth -= dmg/3; 
    }
    public void PoisonAction(NpcUnit enemy){
        enemy.debuff = "Poison";
    }

    public bool DebuffAction(NpcUnit gameChar){
        if(gameChar.debuff == "Poison"){
            gameChar.curHealth -=2; 
            return true; 
        }
        return false; 
    }

}
