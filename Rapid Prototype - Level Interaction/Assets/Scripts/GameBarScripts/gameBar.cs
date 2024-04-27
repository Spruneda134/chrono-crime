using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class gameBar : MonoBehaviour
{
    private bool onScreen = false;

    public GameObject MoveListBar;
    public TextMeshPro MoveUnavailable; 

    public TextMeshPro ControlDescription; 

    // Start is called before the first frame update
    void Start()
    {
        MoveUnavailable.sortingOrder = 3; // Adjusts sorting layer
        MoveUnavailable.sortingLayerID = SortingLayer.NameToID("bar"); // refers to our layer

        ControlDescription.sortingOrder = 3; // Adjusts sorting layer
        ControlDescription.sortingLayerID = SortingLayer.NameToID("bar"); // refers to our layer
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) // Check if the 'm' key is pressed
        {
            MoveUnavailable.text = ""; 
            HandleMKeyPress();
        }
        
    }

    void HandleMKeyPress()
    {
        // position of the gamebar
        Vector3 currentPosition = transform.localPosition;

        // position of the move list bar
        Vector3 position2 = MoveListBar.transform.localPosition;

        if(onScreen){ //if its on screen, move it off screen
        currentPosition.x = 25;
        onScreen = false;

        position2.x = 8;
        }
        else{ // if its off screen, move it on screen
        currentPosition.x = 10;
        onScreen = true;

        // position2.x = -8;
        }

        // Update the object's position
        transform.localPosition = currentPosition;
        MoveListBar.transform.localPosition = position2;

        Debug.Log("M key pressed!");
    }
}
