using UnityEngine;

public class OnPlayerTriggerDetect : MonoBehaviour
{
    
    private bool _isTriggered = false;

    public GameObject visualiser;
    
    public bool GetIsTriggered()
    {
        return _isTriggered;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isTriggered = true;

            if (visualiser)
            {
                Destroy(visualiser);
            }
        }
    }
}
