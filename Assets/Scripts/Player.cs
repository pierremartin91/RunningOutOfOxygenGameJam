using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Oxygen Settings")]
    [SerializeField] private float _oxygenDepletionRate = 1.0f;
    [SerializeField] private float _maxOxygenAmount = 100.0f;
    [SerializeField] private float _currentOxygenAmount = 100.0f;
    [SerializeField] private float _siphonOxygenDistance = 10.0f;

    private EnemyController _currentSiphonedCrewmate = null;
    private bool _siphoningCurrently = false;

    private Dictionary<string, object> _items = new Dictionary<string, object>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        
    }

    public void UpdatePlayer()
    {
        _currentOxygenAmount -= _oxygenDepletionRate * Time.deltaTime;

        if (_currentOxygenAmount <= 0)
            SceneManager.LoadScene("Scenes/LossScreen");

        if (_siphoningCurrently && _currentSiphonedCrewmate != null)
        {
            if (Vector3.Distance(transform.position, _currentSiphonedCrewmate.transform.position) > _siphonOxygenDistance)
                StopSiphoning();
            else
            {
                RecieveOxygen(_currentSiphonedCrewmate.SiphonOxygen());
                Debug.Log("Siphoning continuining");
            }
        }
    }

    public void StartSiphoning(EnemyController crewmate)
    {
        Debug.Log("Siphoning started player");
        _currentSiphonedCrewmate = crewmate;
        _siphoningCurrently = true;
        AudioManager.Instance.PlayerLoopStart(AudioManager.Instance.SiphonOxygenSFX);
    }

    public void StopSiphoning()
    {
        Debug.Log("Siphoning stopped player");
        _currentSiphonedCrewmate = null;
        _siphoningCurrently = false;
        AudioManager.Instance.PlayerLoopStop();
    }

    // returns true if siphoning has started, and false if stopped
    public bool ToggleSiphoning(EnemyController crewmate)
    {
        if (_siphoningCurrently)
        {
            StopSiphoning();
            return false;
        }
        else
        {
            StartSiphoning(crewmate);
            return true;
        }

    }

    public bool IsSiphoning()
    {
        return _siphoningCurrently;
    }


    // To be called when the player is siphoning oxygen from another crewmember.
    public void RecieveOxygen(float oxygenAmount)
    {
        _currentOxygenAmount += oxygenAmount;
        if (_currentOxygenAmount > _maxOxygenAmount)
            _currentOxygenAmount = _maxOxygenAmount;
    }

    public float OxygenPercentageLeft()
    {
        return _currentOxygenAmount / _maxOxygenAmount;
    }

    public float CurrentOxygenAmount()
    {
        return _currentOxygenAmount;
    }

    public float MaxOxygenAmount()
    {
        return _maxOxygenAmount;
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
