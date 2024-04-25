using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCController : MonoBehaviour, Interactable
{
    public void Interact()
    {
        Debug.Log("Interacting with NPC");
        StartCoroutine(LoadAsyncScene());
    }

    IEnumerator LoadAsyncScene(){
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("TestCombatSceneB");

        while(!asyncLoad.isDone)    
        { yield return null; }

    }

}
