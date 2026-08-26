using UnityEngine;

namespace Player
{
    public class ParticleManager : MonoBehaviour
    {
        public ParticleSystem mainThrusterParticles;

        public ParticleSystem leftThrusterParticles;
        public ParticleSystem rightThrusterParticles;

        private InputController _inputController;
        private RocketPlayer _rocketPlayer;
        
        void Start()
        {
            _inputController = GetComponent<InputController>();
            _rocketPlayer = GetComponent<RocketPlayer>();
        }

        // Update is called once per frame
        void Update()
        {

            ManageSideParticles();
            ManageMainParticl();
            
            if (_rocketPlayer.IsPlayerDead())
            {
                ResetParticleState();
            }
        }

        private void ManageMainParticl()
        {
            if (_inputController.getJump() > 0)
            {
                if (!mainThrusterParticles.isPlaying)
                {
                    mainThrusterParticles.Play();
                }
            }
            else
            {
                mainThrusterParticles.Stop();
            }
        }

        private void ManageSideParticles()
        {
            if (_inputController.getHorizontal() > 0)
            {
                if (!leftThrusterParticles.isPlaying)
                {
                    leftThrusterParticles.Play();
                }
            }
            else
            {
                leftThrusterParticles.Stop();
            }

            if (_inputController.getHorizontal() < 0)
            {
                if (!rightThrusterParticles.isPlaying)
                {
                    rightThrusterParticles.Play();
                }
            }
            else
            {
                rightThrusterParticles.Stop();
            }
        }

        public void ResetParticleState()
        {
            mainThrusterParticles.Stop();
            leftThrusterParticles.Stop();
            rightThrusterParticles.Stop();
        }
    }
}