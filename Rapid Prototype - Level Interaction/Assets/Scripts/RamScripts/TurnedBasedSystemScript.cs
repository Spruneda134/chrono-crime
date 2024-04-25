using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    public TextMeshProUGUI playerInfo; 
    public PointerHover selectScript; 
    public SpriteRenderer backBtn; 
    public ActionTest actionSelected; 
    public string btnName; 
    bool pressedBackBtn =false ; 
    public Unit Player; 
    void Update(){
        playerInfo.text = 
        "Player: "+"\n"+
        "Health: "+Player.curHealth+"\n"+ 
        "Debuff: "+Player.debuff+"\n"+
        "Buff: "+Player.buff+"\n";
    }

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

    IEnumerator EnemyAction(int n){
        switch(n){
            case 0:
                stateText.text = "Enemy uses Bleep Blop";
                yield return new WaitForSeconds(1f);
                stateText.text = "You take 10 damage";
                Player.curHealth -= 10;
                yield return new WaitForSeconds(2f);
                break; 
            case 1: 
                stateText.text = "Enemy uses Fiber Optics";
                yield return new WaitForSeconds(1f);
                stateText.text = "Player defence is down...";
                Player.debuff = "DefenceDown";
                yield return new WaitForSeconds(2f);
                break; 
            case 2:
                stateText.text = "Enemy uses Systems Scan";
                yield return new WaitForSeconds(1f);
                stateText.text = "Enemy attack power has gone up!";
                selectScript.GetSet.buff = "PowerUp";
                yield return new WaitForSeconds(2f);
                break; 
            case 3:
                stateText.text = "Enemy gazes at flower";
                yield return new WaitForSeconds(1f);
                stateText.text = "Nothing happens... ";
                yield return new WaitForSeconds(2f);
                break; 
            default:
                // someting went wrong 
                break; 
        }
        StartCoroutine(PlayerTurn());
        selectScript.GetSet = null; 
    }

    IEnumerator EnemyTurn(){
        yield return new WaitForSeconds(3f);
        state = States.enemyTurn; 
        backBtn.enabled = false; 
        stateText.text = "Enemy Turn: ";
        yield return new WaitForSeconds(2f);

        int rnd = UnityEngine.Random.Range(0,3); 

        StartCoroutine(EnemyAction(rnd));
        
    }

    IEnumerator ActionCommence(){
        // what action did player press

        if(btnName == "Punch"){
            actionSelected.ActionPunch(selectScript.GetSet);
            stateText.text = actionSelected.name + " dealt " + actionSelected.dmg + " to " + selectScript.GetSet;
            yield return new WaitForSeconds(3f);
        }
        else if(btnName == "Heal"){
            actionSelected.ActionHeal(Player);
            stateText.text = actionSelected.name + " Healed Player " + actionSelected.heal; 
            yield return new WaitForSeconds(3f);
        }
        else if(btnName =="MultiHit"){
            actionSelected.MutliHitAction(selectScript.GetSet);
            stateText.text = actionSelected.name + " Hit Enemy 3 times ";  
            yield return new WaitForSeconds(3f);
        }
        else if(btnName =="Poison"){
            actionSelected.PoisonAction(selectScript.GetSet);
            stateText.text = actionSelected.name + " Poisoned Enemy " ;  
            yield return new WaitForSeconds(3f);
        }
        else{
            //something went wrong
            stateText.text = "somethin went wrong";
        }
        
    }
    
    bool EndPhase(){
        if(selectScript.GetSet == null)
            return false; 
        if(actionSelected == null)
            return false; 
        Debug.Log("Endphase");
        backBtn.enabled = false; 

        // this is hard coded for a single script 
        StartCoroutine(ActionCommence());
        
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
            StartCoroutine(EnemyTurn());  
        }
        return true;
    }
    
    IEnumerator PlayerWin(){
        stateText.text = "Defeated " + selectScript.GetSet; 
        yield return new WaitForSeconds(2f);
        //load previous scene with defeated enemy 
        StartCoroutine(LoadAsyncScene());
    }

    IEnumerator LoadAsyncScene(){
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("LevelDesign");

        while(!asyncLoad.isDone)    
        { yield return null; }
    }
    IEnumerator PlayerLose(){
        stateText.text = "You were Defeated... ";
        yield return new WaitForSeconds(3f);
        // load a restart screne or load scene before fighting npc
        StartCoroutine(LoadAsyncScene());
    }


    public void ButtonPressed(Button _btn){
        if(state != States.playerTurnA)
            return; 
        // after btn press have the abort btn reveal itself 
        backBtn.enabled = true; 

        btnName = _btn.name; 

        
        if(btnName == "Heal"){
            actionSelected.ActionHeal(Player);
            stateText.text = "selected: " + btnName; 
            
        }else{
            stateText.text = "selected: " + btnName + "\n Select Enemy: ";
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

}
