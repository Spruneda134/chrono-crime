using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HallwayTerminal : MonoBehaviour, Interactable
{
    public GameObject HallwayDoor;
    public void Interact()
    {
        Debug.Log("Interacting with hallway terminal");
        HallwayDoor.SetActive(false);
    }
}
