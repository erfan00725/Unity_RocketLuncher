using UnityEngine;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        public float forcePower = 110;
        public float rotateSpeed = 150;

        private InputController _inputController;
        private Rigidbody _rb;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _inputController = GetComponent<InputController>();
            _rb = GetComponent<Rigidbody>();
        }

        void FixedUpdate()
        {
            float jump = _inputController.getJump();
            float horizontal = _inputController.getHorizontal();

            if (jump > 0)
            {
                _rb.AddRelativeForce(Vector3.up * (jump * forcePower * Time.deltaTime * 100));
            }

            if (horizontal != 0)
            {
                _rb.AddTorque(Vector3.back * (horizontal * Time.deltaTime * rotateSpeed));
            }
        }
    }
}