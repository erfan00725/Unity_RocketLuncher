using UnityEngine;

public class MoveOnTrigger : MonoBehaviour
{
    public Transform targetDestination;
    
    public OnPlayerTriggerDetect onPlayerTriggerDetect;

    public bool isLoop = false;

    public float speed = 100f;
    
    private Vector3 _startPostion;
    private Vector3 _targetPostion;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _startPostion = transform.position;
        _targetPostion = targetDestination.position;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (onPlayerTriggerDetect.GetIsTriggered())
        {
            transform.position = Vector3.MoveTowards(transform.position, targetDestination.position, speed * Time.deltaTime);
            if (isLoop)
            {
                if (transform.position == targetDestination.position)
                {
                    _targetPostion = _startPostion;
                }
                else if (transform.position == _startPostion)
                {
                    _targetPostion = targetDestination.position;
                }
            }
        }
        
    }
    
    
}
