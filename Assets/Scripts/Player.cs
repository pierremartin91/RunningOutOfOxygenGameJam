using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Oxygen Settings")]
    [SerializeField] private float _oxygenDepletionRate = 1.0f;
    [SerializeField] private float _maxOxygenAmount = 100.0f;
    [SerializeField] private float _currentOxygenAmount = 100.0f;


    private Dictionary<string, object> _items = new Dictionary<string, object>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        
    }

    // Update is called once per frame
    public void UpdatePlayer()
    {
        
    }

    // To be called when the player is siphoning oxygen from another crewmember.
    public void RecieveOxygen(float oxygenAmount)
    {
        _currentOxygenAmount += oxygenAmount;
        if (_currentOxygenAmount > _maxOxygenAmount)
            _currentOxygenAmount = _maxOxygenAmount;
    }

    public bool OutOfOxygen()
    {
        return _currentOxygenAmount <= 0.0f;
    }

    // Used to check if player has said item when time is needed
    public bool HasItem(string itemName)
    {  
        return _items.ContainsKey(itemName); 
    }

    // Used when item acquired in game
    public void AcquireItem(string itemName, object theItem)
    {
        _items[itemName] = theItem;
        Debug.Log("Item" + itemName + "acquired");
    }

}
