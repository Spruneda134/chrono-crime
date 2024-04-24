using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class TurnedBasedSystemScript : MonoBehaviour
{
    /*
        playerTurnA is referring to player selecting an action 
        playerTurnB is referring to player selecting a enemy after 
        selecting a action.  
    */
    public enum States { setUp, playerTurnA, playerTurnB, enemyTurn, won, lose}
    public States state;
    public TextMeshProUGUI stateText; 
    public PointerHover selectScript; 
    public SpriteRenderer backBtn; 

    // get player inputs
    public ActionTest actionSelected; 
    bool pressedBackBtn =false ; 
    public Unit Player; 

    // Start is called before the first frame update
    void Start()
    {
        backBtn.enabled = false; 
        state = States.setUp;
        actionSelected = GetComponent<ActionTest>(); 
        StartCoroutine(Setup()); 
    }

    IEnumerator Setup(){
        state = States.setUp; 
        stateText.text = "Setting up...";
        yield return new WaitForSeconds(3f);

        StartCoroutine(PlayerTurn()); 
    }

    IEnumerator PlayerTurn(){
        stateText.text = "Player Turn: ";
        yield return new WaitForSeconds(1f);
        stateText.text = "Select action: ";
        state = States.playerTurnA;
    }

    IEnumerator EnemyTurn(){
        yield return new WaitForSeconds(3f);
        state = States.enemyTurn; 
        backBtn.enabled = false; 
        stateText.text = "Enemy Turn: ";
        yield return new WaitForSeconds(2f);
        stateText.text = "Enemy uses Bleep Blop";
        yield return new WaitForSeconds(1f);
        stateText.text = "You take 507 damage";
        Player.DealDamage(507);
        yield return new WaitForSeconds(2f);
        StartCoroutine(PlayerTurn());
    }
    
    //needs both btn and enemyUnit
    bool EndPhase(){
        if(selectScript.GetSet == null)
            return false; 
        if(actionSelected == null)
            return false; 
        Debug.Log("Endphase");
        backBtn.enabled = false; 

        // this is hard coded for a single script 
        if(actionSelected.name == "Punch"){
            actionSelected.ActionPunch(selectScript.GetSet);
            stateText.text = actionSelected.name + " dealt " + actionSelected.dmg + " to " + selectScript.GetSet;
        }
        else if(actionSelected.name == "Heal"){
            actionSelected.ActionHeal(Player);
            stateText.text = actionSelected.name + " Healed Player " + actionSelected.heal; 
        }
        else if(actionSelected.name =="MultiHit"){}
        else if(actionSelected.name =="PlayDead"){}
        else{
            //something went wrong
        }
        // check if unit enemy is dead,
        if(selectScript.GetSet.curHealth <= 0)
        {
            // player has won
            StartCoroutine(PlayerWin());
        }
        else if(Player.curHealth <= 0){
            // plahyer has lost
            StartCoroutine(PlayerLose());
        }
        else{
            // game is ongoing
            actionSelected = null; 
            selectScript = null;
            StartCoroutine(EnemyTurn());  
        }
        Debug.Log(selectScript);Debug.Log(actionSelected);
        return true;
    }
    
    IEnumerator PlayerWin(){
        stateText.text = "Defeated " + selectScript.GetSet; 
        yield return new WaitForSeconds(2f);
        //load previous scene with defeated enemy 

    }

    IEnumerator PlayerLose(){
        stateText.text = "You were Defeated... ";
        yield return new WaitForSeconds(3f);
    }


    public void ButtonPressed(Button _btn){
        if(state != States.playerTurnA)
            return; 
        // after btn press have the abort btn reveal itself 
        backBtn.enabled = true; 

        stateText.text = "selected: " + _btn + " Select Enemy: ";
        Debug.Log(actionSelected.name);
        if(actionSelected.name == "Heal"){
            actionSelected.ActionHeal(Player);
            StartCoroutine(EnemyTurn());
        }else{
            // save btn, deactivate buttons, wait for enemy selection
            state = States.playerTurnB;
            StartCoroutine(WaitForSelectEnemy());
        }
        
    }

    IEnumerator WaitForSelectEnemy(){
        yield return StartCoroutine(SelectEnemy());
    }

    private IEnumerator SelectEnemy(){
        bool loop = false; 
        while(!loop){
            // if click on enemy, loop = true
            if(Input.GetKeyDown("backspace")){
                Debug.Log("backBtn");
                StartCoroutine(Setup());
                loop = true; 
            }
            else if(pressedBackBtn){
                Debug.Log("backBtn");
                StartCoroutine(Setup());
                loop = true; 
                pressedBackBtn = false; 
            }
            else if(EndPhase())
                loop = true; 
            else
                yield return null; 
        }

    }

    public void BackBtnClick(){
        if(state != States.playerTurnB)
            return; 
        pressedBackBtn = true; 
        backBtn.enabled = false; 
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
