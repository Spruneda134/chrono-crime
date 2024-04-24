using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealActionTest : MonoBehaviour
{
    // action: player presses button, player Unit gains health to curHealth

    public int heal = 20; 
    public void ActionHeal(Unit Player){
        Player.curHealth += 20; 
        return ;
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
