using UnityEngine;

namespace Player
{
    public class AudioManager : MonoBehaviour
    {
        public AudioSource sideEngineAudio;
        public AudioSource mainThrusterAudio;

        private InputController _inputController;
        private RocketPlayer _rocketPlayer;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _inputController = GetComponent<InputController>();
            _rocketPlayer = GetComponent<RocketPlayer>();
        }

        // Update is called once per frame
        void Update()
        {
            ManageMainEngineAudio();
            ManageSideEnginesAudio();
            
            if (_rocketPlayer.IsPlayerDead())
            {
                ResetAudioState();
            }
        }

        private void ManageSideEnginesAudio()
        {
            if (_inputController.getJump() > 0)
            {
                if (!mainThrusterAudio.isPlaying)
                {
                    mainThrusterAudio.Play();
                }
            }
            else
            {
                mainThrusterAudio.Pause();
            }
        }

        private void ManageMainEngineAudio()
        {
            if (_inputController.getHorizontal() != 0)
            {
                if (!sideEngineAudio.isPlaying)
                {
                    sideEngineAudio.Play();
                }
            }
            else
            {
                sideEngineAudio.Pause();
            }
        }

        public void ResetAudioState()
        {
            sideEngineAudio.Stop();
            mainThrusterAudio.Stop();
        }

    }
}
