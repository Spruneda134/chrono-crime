using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionTest : MonoBehaviour
{

    // placment for a action script 
    public int dmg = 10; 
    Unit Enemy;
    public void action(Unit enemy){
        enemy.DealDamage(dmg);
        return; 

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
