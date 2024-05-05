using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public SpriteRenderer target;
    public TurnedBasedSystem flow; 
    public NpcUnit enemyAttri; 
    // Start is called before the first frame update
    void Start()
    {
        target = GetComponentInChildren<SpriteRenderer>();
        target.enabled = false; 
    }

    public NpcUnit GetSet{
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

    public void Clicked(){
        if (flow.state != TurnedBasedSystem.States.playerTurnB)
            return; 
        enemyAttri = GetComponentInParent<NpcUnit>(); 
    }

    
}
