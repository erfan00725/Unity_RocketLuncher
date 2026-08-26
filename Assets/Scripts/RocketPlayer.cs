using System;
using System.Collections;
using CartoonFX;
using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Rocktet : MonoBehaviour
{
    public float forcePower = 20;


    public float rotateSpeed = 50;

    public ParticleSystem particles;
    
    public ParticleSystem leftParticles;
    public ParticleSystem rightParticles;
    
    public AudioSource sideEngingeAudio;
    
    public GameObject explodeParticlesPrefab;
    
    private enum Scenes {FirstLevel, SecondLevel}

        
    private Rigidbody _rb;
    
    private AudioSource _audioSource;
    
    private const float DelayBeforeResetTime = 0.7f;
    
    private float _jump = 0;
    private float _horizontal = 0;
    
    private bool _isDead = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();
        if (explodeParticlesPrefab)
        {
            explodeParticlesPrefab.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (_isDead)
        {
            ResetParticleAudioState();
            return;
        }
        
        _jump = Input.GetAxis("Jump");
        
        _horizontal = Input.GetAxis("Horizontal");
        
        var emission = particles.emission;

        ManageSideParticles();

        if (_horizontal != 0)
        {
            if (!sideEngingeAudio.isPlaying)
            {
                sideEngingeAudio.Play();
            }
        }
        else
        {
            sideEngingeAudio.Pause();
        }
        
        if (_jump > 0)
        {
            if (!_audioSource.isPlaying)
            {
                _audioSource.Play();
            }

            // if (!particles.emission.enabled)
            // {
            //     emission.enabled = true;
            // }
            if (!particles.isPlaying)
            {
                particles.Play();
            }
        }
        else
        {
            _audioSource.Pause();
            particles.Stop();
        }
    }

    private void ResetParticleAudioState()
    {
        particles.Stop();
        leftParticles.Stop();
        rightParticles.Stop();
        sideEngingeAudio.Stop();
        _audioSource.Stop();
    }

    void FixedUpdate()
    {

        if (_jump > 0)
        {
            _rb.AddRelativeForce(Vector3.up * (_jump * forcePower * Time.deltaTime * 100));
        }

        if (_horizontal != 0)
        {
            _rb.AddTorque(Vector3.back * (_horizontal * Time.deltaTime * rotateSpeed));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
        {
            LoadNextLevelIndex(false);
        } else if (collision.gameObject.CompareTag("Obstacle"))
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

    private void ManageSideParticles()
    {
        if (_horizontal > 0)
        {
            if (!leftParticles.isPlaying)
            {
                leftParticles.Play();
            }
        }
        else
        {
            leftParticles.Stop();
        }

        if (_horizontal < 0)
        {
            if (!rightParticles.isPlaying)
            {
                rightParticles.Play();
            }
        }
        else
        {
            rightParticles.Stop();
        }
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
}
