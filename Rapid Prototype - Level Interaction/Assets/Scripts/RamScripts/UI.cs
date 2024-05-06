using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditorInternal;
using UnityEngine;

public class UI : MonoBehaviour
{


    public TextMeshProUGUI gameState; 
    public TextMeshProUGUI playerInfo; 
    public TextMeshProUGUI enemyInfo; 
    public PlayerUnit player;
    public NpcUnit enemy; 
    public TurnedBasedSystem inState; 
    
    void Start(){

    }
    void Update(){
        GetPlayerInfo();
        GetGameState(); 
        GetEnemyInfo(); 
    }

    public void GetPlayerInfo(){
        playerInfo.text = 
        "Player: "+"\n"+
        "Stamina: " + player.stamina+ "\n" + 
        "Health: "+player.curHealth+"\n"+ 
        "Debuff: "+player.debuff+"\n"+
        "Buff: "+player.buff+"\n";
    }

    public void GetEnemyInfo(){
        enemyInfo.text = 
        "Enemy: " +"\n"+
        "Health: "+enemy.curHealth+"\n"+ 
        "Debuff: "+enemy.debuff+"\n"+
        "Buff: "+enemy.buff+"\n";
    }

    public void GetGameState(){
        if(inState.state == TurnedBasedSystem.States.setUp)
            gameState.text = "Game Start!";
        else if(inState.state == TurnedBasedSystem.States.playerTurnB || 
                inState.state == TurnedBasedSystem.States.playerTurnA)
            gameState.text = "Player Turn";
        else if(inState.state == TurnedBasedSystem.States.enemyTurn)
            gameState.text = "Enemy Turn";
        else if(inState.state == TurnedBasedSystem.States.won)
            gameState.text = "You WON !!!";
        else if(inState.state == TurnedBasedSystem.States.lose)
            gameState.text = "It's your lose...";
        else if (inState.state == TurnedBasedSystem.States.EndPhase)
            gameState.text = "End Phase";
        else 
            gameState.text = "";
    }

    public void GetActionSeq(){

    }
}
