using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class attacktext : MonoBehaviour
{
    public TextMeshPro attackNameText; // Reference to the TextMeshPro component
    public attackbar attackname; // Reference to the attackbar script

    void Start()
    {
        UpdateAttackName();

        attackNameText.sortingOrder = 3; // Adjusts sorting layer
        attackNameText.sortingLayerID = SortingLayer.NameToID("bar"); // refers to our layer
    }

    void Update()
    {
        if(attackname.unlocked){
        UpdateAttackName();
        }
    }

    void UpdateAttackName()
    {
        if (attackname != null && attackname.unlocked)
        {
            attackNameText.text = attackname.name; // move has been unlocked
        }
        else
        {
            attackNameText.text = "????"; // has not been unlocked yet
        }
    }
}
