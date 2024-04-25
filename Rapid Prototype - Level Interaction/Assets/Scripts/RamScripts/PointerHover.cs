using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public SpriteRenderer target;
    public TurnedBasedSystemScript flow; 
    Unit enemyAttri; 
    public TextMeshProUGUI enemyInfo; 
    public Unit enem; 
    // Start is called before the first frame update
    void Start()
    {
        target = GetComponentInChildren<SpriteRenderer>();
        target.enabled = false; 
    }

    public Unit GetSet{
        get{ return enemyAttri; }
        set{ enemyAttri = value;}
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        target.enabled = true;
        enemyInfo.text = 
        "Health: "+enem.curHealth+"\n"+ 
        "Debuff: "+enem.debuff+"\n"+
        "Buff: "+enem.buff+"\n";         
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        target.enabled = false;
        enemyInfo.text = ""; 
    }

    public void click(){
        if (flow.state != TurnedBasedSystemScript.States.playerTurnB)
            return; 
        enemyAttri = GetComponentInParent<Unit>(); 
    }

    
}
