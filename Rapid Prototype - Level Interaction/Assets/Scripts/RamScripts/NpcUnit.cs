using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NpcUnit : MonoBehaviour
{
    public int Health;
    public int curHealth;
    public string debuff;
    public string buff;  
    public int dmg ; 

    public TextMeshProUGUI actSeq; 

    void Start(){
        Health = 25;
        curHealth = 25; 
        debuff = "";
        buff = "";
        dmg = 8; 
    }

    public IEnumerator EnemyActions(int n, PlayerUnit opp){
        switch(n){
            case 0:
                actSeq.text = "Enemy uses Bleep Blop";
                yield return new WaitForSeconds(1f);
                if(opp.debuff == "DefenceDown" && buff == "PowerUp"){
                    opp.curHealth -= (int)(opp.Health * 0.70);
                    actSeq.text = "You take BIG damage";
                    }
                else if(opp.debuff == "DefenceDown" || buff == "PowerUp"){
                    opp.curHealth -= 12;
                    actSeq.text = "You take 12 damage";
                    }
                else{
                    // regular attack 
                    actSeq.text = "You take 9 damage";
                    opp.curHealth -= 9;
                }
                yield return new WaitForSeconds(2f);
                break; 
            case 1: 
                actSeq.text = "Enemy uses Fiber Optics";
                yield return new WaitForSeconds(1f);
                actSeq.text = "opp defence is down...";
                opp.debuff = "DefenceDown";
                yield return new WaitForSeconds(2f);
                break; 
            case 2:
                actSeq.text = "Enemy uses Systems Scan";
                yield return new WaitForSeconds(1f);
                actSeq.text = "Enemy attack power has gone up!";
                buff = "PowerUp";
                yield return new WaitForSeconds(2f);
                break; 
            case 3:
                actSeq.text = "Enemy gazes at flower";
                yield return new WaitForSeconds(1f);
                actSeq.text = "Nothing happens... ";
                yield return new WaitForSeconds(2f);
                break; 
            default:
                // someting went wrong 
                break; 
        }
    }
}
