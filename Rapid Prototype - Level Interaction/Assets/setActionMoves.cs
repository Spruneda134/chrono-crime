using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class setActionMoves : MonoBehaviour
{
    // priorityMoves script grab
    public GameObject moveGrab; 
    public priorityMoves actionList; 

    // the buttons to assign the actions
    public Button[] btns; 


    // Start is called before the first frame update
    void Start()
    {
        moveGrab = GameObject.Find("MoveListAlloc");
        actionList = moveGrab.GetComponent<priorityMoves>();
        btns = new Button[4];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
