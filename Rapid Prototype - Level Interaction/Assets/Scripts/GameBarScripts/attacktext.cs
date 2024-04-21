using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class attacktext : MonoBehaviour
{
    public TextMeshPro attackNameText; // Reference to the TextMeshPro component
    public attackbar attackname; // Reference to the attackbar scriptz

    private Color32 blackColor = new Color32(0, 0, 0, 255); 
    private Color32 grayColor = new Color32(64, 130, 167, 255);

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
            if(attackname.onBar){
                attackNameText.color = grayColor;
            }else{
                attackNameText.color = blackColor;
            }
        }
        else
        {
            attackNameText.text = "????"; // has not been unlocked yet
        }
    }
}
