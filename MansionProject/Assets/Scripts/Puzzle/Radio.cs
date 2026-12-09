using UnityEngine;
using UnityEngine.UIElements;

public class Radio : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private GameObject radioKnob;

    [SerializeField] private Vector3[] knobRotations;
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

        radioKnob.transform.localEulerAngles = knobRotations[currentIndex];
        
        PlayRadio();

    } 
    private void PlayRadio()
    {
        audioSource.clip = radioChannels[currentIndex];
        audioSource.Play();
    }
} 

