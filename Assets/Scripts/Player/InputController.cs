using UnityEngine;

namespace Player
{
    public class InputController : MonoBehaviour
{
    private float _jump = 0;
    private float _horizontal = 0;

    // Update is called once per frame
    void Update()
    {
        _jump = Input.GetAxis("Jump");
        
        _horizontal = Input.GetAxis("Horizontal");
    }

    public float getJump()
    {
        return _jump;
    }
    
    public float getHorizontal()
    {
        return _horizontal;
    }
}
}
