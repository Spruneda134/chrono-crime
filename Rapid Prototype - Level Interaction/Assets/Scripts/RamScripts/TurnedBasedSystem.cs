using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TurnedBasedSystem : MonoBehaviour
{
    /*
        playerTurnA is referring to player selecting an action 
        playerTurnB is referring to player selecting a enemy after 
        selecting a action.  
    */
    public enum States { setUp, playerTurnA, playerTurnB, EndPhase, enemyTurn, won, lose}
    public States state;

    // other gameObj components 
    public TextMeshProUGUI actionSeq; 
    public PointerHover selectScript; 
    public SpriteRenderer backBtn; 
    
    // in script variables  
    public string btnName; 

    // Player and Enemy Scripts 
    public PlayerUnit Player; 
    public NpcUnit npc;


    void Start()
    {
        backBtn.enabled = false; 
        state = States.setUp;
        StartCoroutine(Setup()); 
    }

    IEnumerator Setup(){
        state = States.setUp; 
        yield return new WaitForSeconds(3f);
        StartCoroutine(PlayerTurn()); 
    }

    IEnumerator PlayerTurn(){
        yield return new WaitForSeconds(1f);
        actionSeq.text = "Select action: ";
        state = States.playerTurnA;
    }

    IEnumerator EnemyTurn(){
        state = States.enemyTurn; 
        backBtn.enabled = false;
        yield return new WaitForSeconds(3f);
        int rnd = UnityEngine.Random.Range(0,3); 
        yield return StartCoroutine(npc.EnemyActions(rnd, Player));
        EndPhase();
        if(npc != null)
            npc = null; 
        StartCoroutine(PlayerTurn());
    }

    IEnumerator ActionCommence(){
        backBtn.enabled = false; 
        yield return StartCoroutine(Player.PlayerActions(btnName, npc));
        
        EndPhase(); 
        StartCoroutine(EnemyTurn());
    }
    
    public void EndPhase(){
        // check for DoT on both player and enemy 

        // check for game outcome
        if(npc.curHealth <= 0)
        {
            // player has won
            StartCoroutine(PlayerWin());
        }
        else if(Player.curHealth <= 0){
            // plahyer has lost
            StartCoroutine(PlayerLose());
        }
        else{
        }
        if(btnName != null)
            btnName = null; 
    }
    
    IEnumerator PlayerWin(){
        state = States.won;
        actionSeq.text = "Defeated " + npc; 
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
        state = States.lose; 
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
        
        // causes error due to npc not being enabled 
        if(btnName == "Heal"){
            StartCoroutine(ActionCommence());
        }else{
            actionSeq.text = "selected: " + btnName + "\n Select Enemy: ";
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
            npc = selectScript.GetSet;
            if(Input.GetKeyDown("backspace")){
                actionSeq.text = "BackBtn ";
                StartCoroutine(PlayerTurn());
                loop = true; 
            }
            else if(backBtn.enabled == false){
                actionSeq.text = "BackBtn ";
                StartCoroutine(PlayerTurn());
                loop = true; 
            }
            else if(npc != null){
                loop = true;
                StartCoroutine(ActionCommence());
            }
            else
                yield return null; 
        }

    }
    public void BackBtnClick(){
        if(state != States.playerTurnB)
            return; 
        backBtn.enabled = false; 
    }

}
