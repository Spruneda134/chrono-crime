using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PopUpScript : MonoBehaviour
{
    public TextMeshPro PopUpText;

    // Start is called before the first frame update
    void Start()
    {
        PopUpText.sortingOrder = 3; // Adjusts sorting layer
        PopUpText.sortingLayerID = SortingLayer.NameToID("bar"); // refers to our layer
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowPopUp(string message)
    {
        deletemessage();
        PopUpText.text = message;
        StartCoroutine(FadeOutRoutine());
    }

    public void deletemessage()
    {
        PopUpText.text = "";
    }

        private IEnumerator FadeOutRoutine()
    {
        // Wait for 5 seconds
        yield return new WaitForSeconds(4f);

        float currTime = 0f;

        Color startColor = PopUpText.color;
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, 0);

        while (currTime < 2f) // fade duration is 2 seconds
        {
            currTime += Time.deltaTime;
            float t = Mathf.Clamp01(currTime / 2f);
            PopUpText.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }

        deletemessage();
        PopUpText.color = new Color32(0, 0, 0, 255);
    }
    
}
