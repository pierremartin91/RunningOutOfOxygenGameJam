using UnityEngine;

public class OxygenDepletionState : MonoBehaviour
{

  [SerializeField] private float _oxygenLevel;
  [SerializeField] private float _depletionSpeed;

  public float OxygenDepletion()
  {
    float oxygenSiphoned = _depletionSpeed * Time.deltaTime;

    _oxygenLevel = _oxygenLevel - oxygenSiphoned;
    return oxygenSiphoned;

    if (_oxygenLevel < 0)
    {
       //EnemyState CurrentState = EnemyState.Die;
      //hmmmm tricky. can I reference another state script in here or will that fuck everything? 
    }
  }
}
