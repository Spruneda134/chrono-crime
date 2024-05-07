using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemsDialog : MonoBehaviour, Interactable
{
    public attackbar attackname;

    [SerializeField] Dialog dialog;
    public void Interact()
    {
        Debug.Log("Interacting with item");
        StartCoroutine(DialogManager.Instance.ShowDialog(dialog));
        attackname.unlocked = true;
    }
}
