using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BarMoveList : MonoBehaviour
{
    public TextMeshPro MoveListText;
    private bool onScreen = false;
    public GameObject MoveListBar;

    private Vector3 newPosition;

    void Start()
    {
        MoveListText.sortingOrder = 3;
        MoveListText.sortingLayerID = SortingLayer.NameToID("bar");
        newPosition = MoveListBar.transform.localPosition;
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.M)) // Check if the 'm' key is pressed
        {
            if (onScreen)  // if the bar is on screen, it moves it off screen
            {
                newPosition.x = 5; 
                onScreen = false;
                MoveListBar.transform.localPosition = newPosition;
            }
        }
        
    }

    void OnMouseDown()
    {
        Debug.Log("Clicked on " + gameObject.name); // Log the name of the clicked object for debugging


        if (onScreen) // if its alredy on screen, move it off screen
        {
            newPosition.x = 8;
            onScreen = false;
        }
        else // if its off screen, move it on screen
        {
            newPosition.x = -1;
            onScreen = true;
        }

        MoveListBar.transform.localPosition = newPosition; 
    }
}
