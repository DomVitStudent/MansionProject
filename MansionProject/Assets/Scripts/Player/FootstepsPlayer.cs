using NUnit.Framework;
using System.Linq;
using UnityEngine;

public class FootstepsPlayer : MonoBehaviour
{
    private AudioSource audioSource;
    private Rigidbody2D rb;

    [Header("Footstep Settings")]

    [SerializeField] private AudioClip[] footstepSounds; 

    [SerializeField] private float footstepCooldown;

    private float footstepTimer = 0;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>(); 
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.linearVelocity.magnitude > 0.01)
        {
            footstepTimer += Time.deltaTime; 
            if (footstepTimer > footstepCooldown)
            {
                audioSource.clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.Play();
                footstepTimer = 0;
                    
            }

        
        } 
        else
        {
            audioSource.Stop();
        }
    }
}
