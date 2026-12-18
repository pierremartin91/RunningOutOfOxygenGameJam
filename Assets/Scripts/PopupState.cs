using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.VirtualTexturing;

public class PopupState : State
{
    [SerializeField] private GameObject _panelOne;
    [SerializeField] private GameObject _panelTwo;
    [SerializeField] private GameObject _panelThree;
    [SerializeField] private GameObject _panelFour;


    private void Awake()
    {
    }

    private void OnEnable()
    {
        ;
    }
    private void OnDisable()
    {
    }

    public override void EnterState()
    {
        _panelOne.SetActive(true);
    }

    public override void ExitState()
    {
        _panelOne.SetActive(false);
        _panelTwo.SetActive(false);
        _panelThree.SetActive(false);
        _panelFour.SetActive(false);
    }

    public void PanelTwo()
    {
        _panelOne.SetActive(true);
        _panelTwo.SetActive(true);
    }

    public void PanelThree()
    {
        _panelTwo.SetActive(true);
        _panelThree.SetActive(true);
    }

    public void PanelFour()
    {
        _panelThree.SetActive(true);
        _panelFour.SetActive(true);
    }

    public void StartGame()
    {
        _panelOne.SetActive(true);
        _panelTwo.SetActive(true);

        GameManager.Instance.SwitchState<PlayingState>();
    }


    public override void UpdateState()
    {
        base.UpdateState();
    }
}