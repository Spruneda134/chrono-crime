using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gameBar : MonoBehaviour
{
    private bool onScreen = false;

    public GameObject MoveListBar;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) // Check if the 'm' key is pressed
        {
            // Call your custom method or trigger your desired action here
            HandleMKeyPress();
        }
        
    }

    void HandleMKeyPress()
    {
        // Get the current position of the object
        Vector3 currentPosition = transform.localPosition;

        Vector3 position2 = MoveListBar.transform.localPosition;

        if(onScreen){
        // Set the x value of the position to 23
        currentPosition.x = 25;
        onScreen = false;

        position2.x = 8;
        }
        else{
        currentPosition.x = 13;
        onScreen = true;

        // position2.x = -8;
        }

        // Update the object's position
        transform.localPosition = currentPosition;
        MoveListBar.transform.localPosition = position2;

        // Implement your desired action here
        Debug.Log("M key pressed!");
        // You can add your own logic or function call here
    }
}
