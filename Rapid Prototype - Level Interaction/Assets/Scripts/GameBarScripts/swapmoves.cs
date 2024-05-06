using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class swapmoves : MonoBehaviour
{
    public attackbar attackname; 
    private bool selected = false;

    public GameObject moveAllocObj; 
    public priorityMoves moveAlloc; 


    public GameObject move1;
    public GameObject move2;
    public GameObject move3;
    public GameObject move4;

    private BarMove move1Script;
    private BarMove move2Script;
    private BarMove move3Script;
    private BarMove move4Script;

    public TextMeshPro GameText; 
    public GameObject moveDescirObj; 
    public TextMeshPro MoveDescription; 
    public string Description;

    // Start is called before the first frame update
    void Start()
    {
        moveAllocObj = GameObject.Find("MoveListAlloc");
        moveAlloc = moveAllocObj.GetComponent<priorityMoves>();

        moveDescirObj = GameObject.Find("descriptionbar");
        MoveDescription = moveDescirObj.GetComponent<TextMeshPro>();
        
        move1Script = move1.GetComponent<BarMove>();
        move2Script = move2.GetComponent<BarMove>();
        move3Script = move3.GetComponent<BarMove>();
        move4Script = move4.GetComponent<BarMove>();

        // get name of actions to array 
        moveAlloc.UpdateMove1(move1Script.attack);
        moveAlloc.UpdateMove2(move2Script.attack);
        moveAlloc.UpdateMove3(move3Script.attack);
        moveAlloc.UpdateMove4(move4Script.attack);
        Debug.Log(move1Script.attack);

        MoveDescription.sortingOrder = 3;
        MoveDescription.sortingLayerID = SortingLayer.NameToID("bar");
    }

    // Update is called once per frame
    void Update()
    {
        if (selected){
            if (Input.GetMouseButtonDown(0)){
                // Get the mouse position in screen coordinates
                Vector3 mousePos = Input.mousePosition;
                // Debug.Log("Mouse Clicked at Screen Coordinates: " + mousePos);

                if (move1Script.swappable){
                    // if move1 was selected
                    Debug.Log("swapped with 1!");
                    selected = false;
                    move1Script.attack.onBar = false;
                    attackname.onBar = true;
                    move1Script.attack = attackname;
                    moveAlloc.UpdateMove1(move1Script.attack);
                    // move1scr.ChangeAttackScript(selfattack);
                    move1Script.swappable = false;
                }
                else if (move2Script.swappable){
                    // if move2 was selected
                    Debug.Log("swapped with 2!");
                    selected = false;
                    move2Script.attack.onBar = false;
                    attackname.onBar = true;
                    move2Script.attack = attackname;
                    moveAlloc.UpdateMove2(move2Script.attack);
                    // move2scr.ChangeAttackScript(selfattack);
                    move2Script.swappable = false;
                }
                else if (move3Script.swappable){
                    // if move3 was selected
                    Debug.Log("swapped with 3!");
                    selected = false;
                    move3Script.attack.onBar = false;
                    attackname.onBar = true;
                    move3Script.attack = attackname;
                    moveAlloc.UpdateMove3(move3Script.attack);
                    // move3scr.ChangeAttackScript(selfattack);
                    move3Script.swappable = false;
                }
                else if (move4Script.swappable){
                    // if move4 was selected
                    Debug.Log("swapped with 4!");
                    selected = false;
                    move4Script.attack.onBar = false;
                    attackname.onBar = true;
                    move4Script.attack = attackname;
                    moveAlloc.UpdateMove4(move4Script.attack);
                    // move4scr.ChangeAttackScript(selfattack);
                    move4Script.swappable = false;
                }
            }

        }
        
    }


        //739.00, 342.80
        //915, 290
        // 915 224
        //915 162
        //915 106



// if i click itself
    void OnMouseDown()
    {

        if (!attackname.unlocked){
            Debug.Log("can not be selected!");
            selected = false;
        }
        else if(attackname.onBar){
            Debug.Log("can not be selected!");
            selected = false;
        }
        else{
            Debug.Log(attackname.name + " was selected!");
            selected = true;
            GameText.text = ""; 

        }
        move1Script.swappable = false;
        move2Script.swappable = false;
        move3Script.swappable = false;
        move4Script.swappable = false;
    }

    void OnMouseOver()
    {
        //If your mouse hovers over the GameObject with the script attached, output this message
        if(attackname.unlocked){
            MoveDescription.text = Description;
        }

        if (!attackname.unlocked){
            GameText.text = "Move has not been unlocked yet";
            MoveDescription.text = "????";
        }
        else if(attackname.onBar){
            GameText.text = "Move is already on bar";
        }
    }

    void OnMouseExit()
    {
        //The mouse is no longer hovering over the GameObject so output this message each frame
        MoveDescription.text = "";
        GameText.text = "";
    }

}
