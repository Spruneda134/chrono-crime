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

    // get player inputs
    public ActionTest actionSelected = null; 

    // Start is called before the first frame update
    void Start()
    {
        state = States.setUp;
        StartCoroutine(Setup()); 
    }

    IEnumerator Setup(){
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

    void EnemyTurn(){
        stateText.text = "Enemy Turn: ";

        
    }
    
    //needs both btn and enemyUnit
    bool EndPhase(){
        if(selectScript.GetSet == null)
            return false; 
        if(actionSelected == null)
            return false; 
        Debug.Log("Endphase");

        // use a action script to perfrom action on the unit script

        // win 

        // lose
        return true;
    }


    public void ButtonPressed(Button _btn){
        if(state != States.playerTurnA)
            return; 
        stateText.text = "Select Enemy: ";
        actionSelected = _btn.GetComponent<ActionTest>() ; 
        Debug.Log(_btn);
        // save btn, deactivate buttons, wait for enemy selection
        state = States.playerTurnB;
        StartCoroutine(WaitForSelectEnemy());
    }

    IEnumerator WaitForSelectEnemy(){
        yield return StartCoroutine(SelectEnemy());
        EnemyTurn(); 
    }

    private IEnumerator SelectEnemy(){
        bool loop = false; 
        while(!loop){
            // if click on enemy, loop = true
            //Debug.Log("in loop ");
            if(Input.GetKeyDown("backspace")){
                stateText.text = "Abort action... ";
                yield return new WaitForSeconds(2f);
                StartCoroutine(PlayerTurn()); 
                loop = true; 
            }
            if(EndPhase()){
                loop = true; 
            }
                

            yield return null; 
        }

    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
