using UnityEngine;

public class PhysicOnTrigger : MonoBehaviour
{
    
    public OnPlayerTriggerDetect onPlayerTriggerDetect;
    
    private Rigidbody _rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();

        if (_rb)
        {
            _rb.isKinematic = true;
            _rb.useGravity = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (onPlayerTriggerDetect.GetIsTriggered() && _rb)
        {
            _rb.useGravity = true;
            _rb.isKinematic = false;
        }
        
    }
}
