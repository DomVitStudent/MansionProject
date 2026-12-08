using UnityEngine;

public class Radio : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip[] radioChannels;  
    private int currentIndex = 0;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        PlayRadio();
    }

    public void ChangeChannel()
    {
        currentIndex = (currentIndex + 1) % radioChannels.Length;

        PlayRadio();

    } 
    private void PlayRadio()
    {
        audioSource.clip = radioChannels[currentIndex];
        audioSource.Play();
    }
} 

