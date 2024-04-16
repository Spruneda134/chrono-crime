using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Import the TextMeshPro namespace

public class BarStamina : MonoBehaviour
{
    public int maxStamina = 100; // Maximum health value
    public int currentStamina = 100; // Current health value

    public TextMeshPro staminaText; // Reference to the TextMeshPro component

    // Start is called before the first frame update
    void Start()
    {
        // Initialize health text
        UpdateStaminaText();

        staminaText.sortingOrder = 3; // Adjust the sorting order as needed
        staminaText .sortingLayerID = SortingLayer.NameToID("bar");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Update the health text
    void UpdateStaminaText()
    {
        if (staminaText != null)
        {
            staminaText.text = "Stamina: " + currentStamina + " / " + maxStamina;
        }
    }
}
