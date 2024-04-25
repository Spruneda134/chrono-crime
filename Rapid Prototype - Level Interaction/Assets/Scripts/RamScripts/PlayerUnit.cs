using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUnit : MonoBehaviour
{
    public int Health;
    public int curHealth;
    public string debuff;
    public string buff;  

    void Start(){
        Health = 15;
        curHealth = 15; 
        debuff = "";
        buff = "";
    }
}
