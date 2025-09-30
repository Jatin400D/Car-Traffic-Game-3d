using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private AudioSource Source;
    public static SoundManager instamce { get; private set; }



    private void Awake()
    {
        instamce = this;
        Source = GetComponent<AudioSource>();
    }


    public void Playsound(AudioClip clip)
    {
        Source.PlayOneShot(clip);
    }
}
