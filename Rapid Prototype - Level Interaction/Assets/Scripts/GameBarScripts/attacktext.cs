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

        attackNameText.sortingOrder = 3; // Adjust the sorting order as needed
        attackNameText.sortingLayerID = SortingLayer.NameToID("bar");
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
            attackNameText.text = attackname.name; // Assuming attackbar has a "name" property
        }
        else
        {
            attackNameText.text = "????"; // Or set a default text if attackbar is not unlocked or attackname is null
        }
    }
}
