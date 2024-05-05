using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUnit : MonoBehaviour
{
    public int Health;
    public int curHealth;
    public string debuff;
    public string buff;  

    // evey move has a cost of stamina  
    public int stamina; 

    public int dmg; 
    public int heal; 
    public TextMeshProUGUI actSeq; 

    void Start(){
        Health = 20;
        curHealth = 20; 
        stamina = 100; 
        debuff = "";
        buff = "";
        dmg = 7; 
        heal = 9; 
    }

    /*
    ---Starter Moves---
    1. Punch
    weak damage, no stam drain

    2. Kick
    weak damage, more than punch, 5 stam drain

    3. Partial Heal / Lesser heal
    heals partial health, 15 stam drain

    4. Enemy Debuff / Insight
    lowers Enemy defence, 10 stam drain

    ---Moves Gained From Defeating Enemies---
    5. Strong Punch
    strong damage, 15 stam drain

    ---Moves Gained From Looking around the room---

    6. Full Heal
    Heals health to max, 40 stam drain

    7. Player Buff
    Buffs player damage, 10 stam drain
    */

    public IEnumerator PlayerActions(string act, NpcUnit opp){
        if(buff == "Attack UP")
            dmg = (int)(dmg * 1.8); 
        // all the moves the player can make
        if(act == "Punch"){
            opp.curHealth -= dmg; 
            yield return new WaitForSeconds(2f);
        }
        else if(act == "Partial Heal"){
            if(stamina < 15){
                // cannot do action 
                actSeq.text = "Didn't have enough stamina!";
                yield return new WaitForSeconds(2f);
            }else{
                stamina -= 15; 
                curHealth += heal; 
                yield return new WaitForSeconds(2f);
            }
        }
        else if(act =="Kick"){
            if(stamina < 5){
                actSeq.text = "Didn't have enough stamina!";
                yield return new WaitForSeconds(2f);

            }else{
                stamina -= 5; 
                opp.curHealth -= (int)(dmg * 1.5); 
                yield return new WaitForSeconds(3f);
            }
        }
        else if(act =="Enemy Debuff"){
            if(stamina < 10){
                actSeq.text = "Didn't have enough stamina!";
                yield return new WaitForSeconds(2f);
            }else{
                stamina -=10; 
                opp.debuff = "Defense Down";
            }
        }
        else if(act == "Strong Punch"){
            if(stamina < 15){
                actSeq.text = "Didn't have enough stamina!";
                yield return new WaitForSeconds(2f);
            }else{
                stamina -= 15; 
                opp.curHealth -= dmg * 2;
            }
        }
        else if(act == "Full Heal"){
            if(stamina < 40){
                actSeq.text = "Didn't have enough stamina!";
                yield return new WaitForSeconds(2f);
            }else{
                stamina -= 40; 
                curHealth = Health;
            }
        }
        else if(act == "Player Buff"){
            if(stamina < 10){
                actSeq.text = "Didn't have enough stamina!";
                yield return new WaitForSeconds(2f);
            }else{
                stamina -= 10; 
                buff = "Attack UP";
            }
        }
        else{
            //something went wrong
            actSeq.text = "somethin went wrong";
        }
    }

    

}
