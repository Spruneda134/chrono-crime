using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerUnit : MonoBehaviour
{
    public int Health;
    public int curHealth;
    public string debuff;
    public string buff;  
    public int dmg; 
    public int heal; 

    public TextMeshProUGUI actSeq; 

    void Start(){
        Health = 15;
        curHealth = 15; 
        debuff = "";
        buff = "";
        dmg = 7; 
        heal = 9; 
    }

    public IEnumerator PlayerActions(string act, NpcUnit opp){
        // all the moves the player can make
        if(act == "Punch"){
            opp.curHealth -= dmg; 
            yield return new WaitForSeconds(3f);
        }
        else if(act == "Heal"){
            curHealth += heal; 
            yield return new WaitForSeconds(3f);
        }
        else if(act =="MultiHit"){
            yield return new WaitForSeconds(3f);
        }
        else if(act =="Poison"){
            yield return new WaitForSeconds(3f);
        }
        else if(act =="Smoke Grenade"){}
        else if(act =="Flash Grenade"){}
        else if(act =="Knife Throw"){}
        else if(act =="Adrenaline Rush"){}
        else if(act =="Self Destruct"){}
        else if(act =="Kick"){}
        else{
            //something went wrong
            actSeq.text = "somethin went wrong";
        }
    }

}
