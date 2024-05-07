using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossNPCController : MonoBehaviour, Interactable
{
    [SerializeField] Dialog dialog;
    public GameObject actionMoves; 
    

    // ram script edit, get enemy object to remove it 
    public GameObject BossNPC; 
    //move 5
    public attackbar attackname;

    void Start(){
        BossNPC = GameObject.Find("BossNPC");
        actionMoves = GameObject.Find("MoveListAlloc");
    }
    void Update(){
        if(actionMoves.GetComponent<priorityMoves>().dead == true){
            attackname.unlocked = true;
            BossNPC.SetActive(false);
        }
    }
    public void Interact()
    {
        
        Debug.Log("Interacting with BossNPC");
        //StartCoroutine(DialogManager.Instance.ShowDialog(dialog)); // for dialog, still working on it
        StartCoroutine(LoadAsyncScene());
    }

    IEnumerator LoadAsyncScene(){
        Scene curScene = SceneManager.GetActiveScene(); 
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("TestCombatSceneC", LoadSceneMode.Additive);

        while(!asyncLoad.isDone)    
        { yield return null; }

        SceneManager.MoveGameObjectToScene(actionMoves, SceneManager.GetSceneByName("TestCombatSceneC"));

        SceneManager.UnloadSceneAsync(curScene);

    }

}
