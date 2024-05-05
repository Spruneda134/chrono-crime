using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCController : MonoBehaviour, Interactable
{
    [SerializeField] Dialog dialog;
    public GameObject actionMoves; 
    public void Interact()
    {
        actionMoves = GameObject.Find("MoveListAlloc");
        Debug.Log("Interacting with NPC");
        //StartCoroutine(DialogManager.Instance.ShowDialog(dialog)); // for dialog, still working on it
        StartCoroutine(LoadAsyncScene());
    }

    IEnumerator LoadAsyncScene(){
        Scene curScene = SceneManager.GetActiveScene(); 
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("TestCombatSceneB", LoadSceneMode.Additive);

        while(!asyncLoad.isDone)    
        { yield return null; }

        SceneManager.MoveGameObjectToScene(actionMoves, SceneManager.GetSceneByName("TestCombatSceneB"));

        SceneManager.UnloadSceneAsync(curScene);

    }

}
