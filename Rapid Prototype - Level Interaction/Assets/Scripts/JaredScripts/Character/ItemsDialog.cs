using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemsDialog : MonoBehaviour, Interactable
{
    [SerializeField] Dialog dialog;
    public void Interact()
    {
        Debug.Log("Interacting with item");
        StartCoroutine(DialogManager.Instance.ShowDialog(dialog));
    }
}
