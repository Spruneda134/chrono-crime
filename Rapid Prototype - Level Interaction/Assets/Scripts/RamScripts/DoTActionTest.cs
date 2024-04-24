using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoTActionTest : MonoBehaviour
{
    /*
    DoT action is damage over time action
    player pressed button -> player selects enemy -> enemy gains a status affect
    poison
    */

    public void DoTAction(Unit enemy){
        enemy.status = "poison";
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
