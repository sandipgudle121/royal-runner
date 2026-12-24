using System;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class Rock : MonoBehaviour
{
    CinemachineImpulseSource cinemachineImpulseSource;
    [SerializeField] ParticleSystem collisionParticleSystem;
    [SerializeField] AudioSource boulderSmashAudio;
    [SerializeField] float collisionCooldown = 1.0f;
    float collisionTimer = 1.0f;
    void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        collisionTimer += Time.deltaTime;   
    }

    void OnCollisionEnter(Collision other)
    {
        if(collisionTimer < collisionCooldown)
            return;
        
        FireImpulse();
        CollisionFX(other);
        collisionTimer = 0.0f;
    }

    void FireImpulse()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = 1.0f / distance;
        shakeIntensity = Mathf.Min(shakeIntensity, 1.0f);
        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }

    void CollisionFX(Collision other)
    {
        ContactPoint contactPoint = other.contacts[0];
        collisionParticleSystem.transform.position = contactPoint.point;
        collisionParticleSystem.Play();
        boulderSmashAudio.Play();
    }
}
