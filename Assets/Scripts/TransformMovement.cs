using UnityEngine;

public class TransformMovement : MonoBehaviour
{
    public bool isScaleChange = false;
    public Vector3 endScale = Vector3.one ;
    public Vector3 rotation = Vector3.zero ;
    public GameObject position ;
    
    public float scaleSpeed = 1f;
    public float positionSpeed = 0.5f;
 
    Vector3 _initialScale;
    
    Vector3 _initialPosition;
    Vector3 _targetPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _initialScale = transform.localScale;
        
        _initialPosition = transform.position;
        _targetPosition = position.transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        if (isScaleChange)
        {
            // Continuous ping-pong, driven by absolute time = frame-rate independent.
            float scaleT = Mathf.PingPong(Time.time * scaleSpeed, 1f);
            transform.localScale = Vector3.Lerp(_initialScale, endScale, scaleT);
        }

        if (position)
        {
            float positionT = Mathf.PingPong(Time.time * positionSpeed, 1f);
            transform.position = Vector3.Lerp(_initialPosition, _targetPosition, positionT);
        }
        
        // Frame-rate independent rotation: rotate by (rotation * rotationSpeed) degrees per second, local space.
        transform.Rotate(rotation * Time.deltaTime);
    }
}
