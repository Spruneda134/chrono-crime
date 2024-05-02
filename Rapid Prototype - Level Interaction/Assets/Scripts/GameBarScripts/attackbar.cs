using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class attackbar : MonoBehaviour
{
    public bool unlocked;
    public bool onBar;
    //public string name;
    public GameObject popup;
    private PopUpScript popup2;
    private int counter = 0;


    // Start is called before the first frame update
    void Start()
    {
        popup2 = popup.GetComponent<PopUpScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (unlocked && counter == 0 && onBar == false){
            counter = 1;
        }
        if (counter == 1){
            popup2.ShowPopUp("You Unlocked a New Move!");
            counter = 2;
        }

        
    }
}
