using System;
using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject _itemDisplayText;
    [SerializeField] string _itemName = "test";

    public void OnInteract(Player player)
    {
        player.AcquireItem(_itemName, null);

        Debug.Log("Item interacted with.");

        this.gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up);   
    }
}
