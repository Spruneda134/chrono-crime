using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Import the TextMeshPro namespace

public class BarHealth : MonoBehaviour
{
    public int maxHealth = 100; // Maximum health value
    public int currentHealth = 100; // Current health value

    public TextMeshPro healthText; // Reference to the TextMeshPro component

    // Start is called before the first frame update
    void Start()
    {
        // Initialize health text
        UpdateHealthText();

        healthText.sortingOrder = 3; 
        healthText.sortingLayerID = SortingLayer.NameToID("bar");
        // Adjust the sorting order as needed

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Update the health text
    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth + " / " + maxHealth;
        }
    }
}
