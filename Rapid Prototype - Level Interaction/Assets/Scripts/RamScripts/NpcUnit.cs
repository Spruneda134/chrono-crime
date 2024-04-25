using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcUnit : MonoBehaviour
{
    public int Health;
    public int curHealth;
    public string debuff;
    public string buff;  

    void Start(){
        Health = 25;
        curHealth = 25; 
        debuff = "";
        buff = "";
    }
}
