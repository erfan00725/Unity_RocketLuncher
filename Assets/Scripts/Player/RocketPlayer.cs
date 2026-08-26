using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Player
{
    public class RocketPlayer : MonoBehaviour
    {


        public GameObject explodeParticlesPrefab;

        private const float DelayBeforeResetTime = 0.7f;

        private bool _isDead = false;


        // Start is called once before the first execution of Update after the MonoBehaviour is created

        void Start()
        {
            if (explodeParticlesPrefab)
            {
                explodeParticlesPrefab.SetActive(false);
            }

        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Finish"))
            {
                LoadNextLevelIndex(false);
            }
            else if (collision.gameObject.CompareTag("Obstacle"))
            {
                _isDead = true;
                if (explodeParticlesPrefab)
                {
                    explodeParticlesPrefab.SetActive(true);
                }

                StartCoroutine(DelayReset(DelayBeforeResetTime));
            }

        }

        private IEnumerator DelayReset(float delay = 1f)
        {
            yield return new WaitForSeconds(delay);
            LoadNextLevelIndex(true);
        }

        private void LoadNextLevelIndex(bool isRetry)
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            if (isRetry)
            {
                LoadScene(currentSceneIndex);
            }
            else
            {
                if (currentSceneIndex + 1 <= SceneManager.sceneCountInBuildSettings - 1)
                {
                    LoadScene(currentSceneIndex + 1);
                }
                else
                {
                    LoadScene(0);
                }
            }
        }

        void LoadScene(int index)
        {
            SceneManager.LoadScene(index);
        }
        
        public bool IsPlayerDead()
        {
            return _isDead;
        }
    }
}