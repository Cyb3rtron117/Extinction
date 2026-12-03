using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource AudioSource;

    public AudioClip[] ambientClips;
    public AudioClip[] ActionClips;

    public int clip;

    public bool playAmbient = true;
    public bool reroll = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NextTrack();        
    }


    void Update()
    {
        if (reroll)
        {
            reroll = false;
            AudioSource.Stop();
            NextTrack();
        }
    }

    void NextTrack()
    {
        if (playAmbient == true)
        {
            clip = Random.Range(0, ambientClips.Length);
            AudioSource.clip = ambientClips[clip];
        }
        else
        {
            clip = Random.Range(0, ActionClips.Length);
            AudioSource.clip = ActionClips[clip];
        }

        AudioSource.Play();

        Invoke("NextTrack", AudioSource.clip.length);
    }
}
