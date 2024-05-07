using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { FreeRoam, Dialog }

public class GameController : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] Camera worldCamera;
    [SerializeField] GameObject npc; // reference to enemy npc
    [SerializeField] GameObject BossDoor; // Reference to the door GameObject
    [SerializeField] GameObject HallwayDoor; // Reference to the door GameObject

    GameState state;

    private void Awake()
    {
        //ConditionsDB.Init();
    }

    private void Start()
    {
        //
        //

        DialogManager.Instance.OnShowDialog += () =>
        {
            state = GameState.Dialog;
        };

        DialogManager.Instance.OnCloseDialog += () =>
        {
            if (state == GameState.Dialog)
                state = GameState.FreeRoam;
        };
    }

    private void Update()
    {
        if (state == GameState.FreeRoam)
        {
            playerController.HandleUpdate();
            CheckNPCState(); // Check NPC state when in FreeRoam state
        }
        else if (state == GameState.Dialog)
        {
            DialogManager.Instance.HandleUpdate();
        }
    }

    private void CheckNPCState()
    {
        if (npc != null && !npc.activeSelf)
        {
            // If NPC is inactive, open the door
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        // Check if the door reference is set
        if (BossDoor != null)
        {
            // Open the door by deactivating its GameObject or by triggering its animation, etc.
            BossDoor.SetActive(false); // Example: Deactivate the door GameObject
            HallwayDoor.SetActive(false); // Example: Deactivate the door GameObject

        }
        else
        {
            Debug.LogWarning("Door reference is not set in GameController!");
        }
    }
}
