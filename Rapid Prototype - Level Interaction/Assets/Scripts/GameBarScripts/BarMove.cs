using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Import the TextMeshPro namespace

public class BarMove : MonoBehaviour
{
    public attackbar attack;
    public bool swappable = false;
    public priorityMoves moveList; 



    public TextMeshPro attackBarNameText; // Reference to the TextMeshPro component

    // Start is called before the first frame update
    void Start()
    {
        // Initialize health text
        UpdateAttackBarName();

        attackBarNameText.sortingOrder = 3; // Adjusts the sorting order
        attackBarNameText.sortingLayerID = SortingLayer.NameToID("bar");
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAttackBarName();
    }

    // Update the health text
    void UpdateAttackBarName()
    {
        if (attackBarNameText != null)
        {
            attackBarNameText.text = attack.name; //sets attack name based on name
        }
    }

    void OnMouseDown()
    {
        swappable = true; // the move has been selected
    }
}
