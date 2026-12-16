using UnityEngine;

public class VisionCone : MonoBehaviour
{
    private bool _canSeePlayer = false;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            _canSeePlayer = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            _canSeePlayer = false;
    }

    public bool PlayerInVision()
    {
        return _canSeePlayer;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
