using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class setActionMoves : MonoBehaviour
{
    // priorityMoves script grab
    public GameObject moveGrab; 
    public priorityMoves actionList; 

    // the buttons to assign the actions
    public string[] moves; 
    public GameObject[] btns; 


    // Start is called before the first frame update
    void Start()
    {
        moveGrab = GameObject.Find("MoveListAlloc");
        actionList = moveGrab.GetComponent<priorityMoves>();
        btns = new GameObject[4];
        // find btns and assign them
        moves = actionList.arrMoves; 
        AssignButtons(); 
    }

    public void AssignButtons(){
        for(int i = 0 ; i < btns.Length; i++){
            btns[i] = GameObject.Find($"Button{i+1}");
            btns[i].GetComponentInChildren<TextMeshProUGUI>().text = moves[i];
        }
    }


}
