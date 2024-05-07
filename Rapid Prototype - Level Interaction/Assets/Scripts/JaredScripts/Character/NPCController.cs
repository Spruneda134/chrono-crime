using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCController : MonoBehaviour, Interactable
{
    [SerializeField] Dialog dialog;
    public GameObject actionMoves; 
    

    // ram script edit, get enemy object to remove it 
    public GameObject NPC; 
    //move 5
    public attackbar attackname;

    void Start(){
        NPC = GameObject.Find("NPC");
        actionMoves = GameObject.Find("MoveListAlloc");
    }
    void Update(){
        if(actionMoves.GetComponent<priorityMoves>().dead == true){
            attackname.unlocked = true;
            NPC.SetActive(false);
        }
    }
    public void Interact()
    {
        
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
