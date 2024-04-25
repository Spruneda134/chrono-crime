using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class priorityMoves : MonoBehaviour
{
    public attackbar[] arrMoves;

    // Start is called before the first frame update
    void Start()
    {
        arrMoves = new attackbar[4];
    }

    public void UpdateMove1(attackbar x){
        arrMoves[0] = x; 
    }
    public void UpdateMove2(attackbar x){
        arrMoves[1] = x; 
    }
    public void UpdateMove3(attackbar x){
        arrMoves[2] = x; 
    }
    public void UpdateMove4(attackbar x){
        arrMoves[3] = x; 
    }

    // Update is called once per frame
    void Update()
    {

    }
}
