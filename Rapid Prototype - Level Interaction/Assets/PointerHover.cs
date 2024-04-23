using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public SpriteRenderer target;
    public TurnedBasedSystemScript flow; 
    Unit enemyAttri; 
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
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        target.enabled = false; 
    }

    public void click(){
        if (flow.state != TurnedBasedSystemScript.States.playerTurnB)
            return; 
        enemyAttri = GetComponentInParent<Unit>(); 
        Debug.Log(GetSet);
    }

    
}
