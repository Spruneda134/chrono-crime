using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class priorityMoves : MonoBehaviour
{
    public string[] arrMoves;
    public bool dead;  

    // Start is called before the first frame update
    void Start()
    {
        arrMoves = new string[4];
    }

    public void UpdateMove1(attackbar x){
        arrMoves[0] = x.name; 
    }
    public void UpdateMove2(attackbar x){
        arrMoves[1] = x.name; 
    }
    public void UpdateMove3(attackbar x){
        arrMoves[2] = x.name; 
    }
    public void UpdateMove4(attackbar x){
        arrMoves[3] = x.name; 
    }

    // Update is called once per frame
    void Update()
    {

    }
}
