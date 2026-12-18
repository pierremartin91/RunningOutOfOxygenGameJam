using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    [SerializeField] private Image _playerHealthBar;
    [SerializeField] Player _player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _playerHealthBar.fillAmount = _player.OxygenPercentageLeft();
    }
}
