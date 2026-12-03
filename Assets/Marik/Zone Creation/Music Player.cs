using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private AudioSource[] audioSources;
    private bool isTransitioning;
    private int currPlayer;
    private int nextPlayer;
    private GameObject Player;

    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        currPlayer = 0;
        nextPlayer = 1;
        audioSources = GetComponents<AudioSource>();
    }
    void FixedUpdate()
    {
        transform.position = Player.transform.position;
        if (isTransitioning)
        {
            audioSources[nextPlayer].volume += .01f;
            audioSources[currPlayer].volume -= .01f;
            if (audioSources[nextPlayer].volume == 1) 
            {
                isTransitioning = false; 
                audioSources[currPlayer].Pause();
                audioSources[currPlayer].volume = 1;
            }
        }
    }
    public void NextTrackStart(AudioClip newTrack)
    {
        if (newTrack == null) {return;}
        isTransitioning = true;
        audioSources[nextPlayer].volume = 0;
        audioSources[nextPlayer].clip = newTrack;
        audioSources[nextPlayer].Play();
    }

    public void NextTrackStartNow(AudioClip newTrack)
    {
        if (newTrack == null) {return;}
        audioSources[currPlayer].Pause();
        audioSources[nextPlayer].clip = newTrack;
        audioSources[nextPlayer].Play();
        ShiftPlayers();
    }
    private void ShiftPlayers()
    {
        currPlayer++;
        nextPlayer++;
        if (nextPlayer == audioSources.Length)
        {
            nextPlayer = 0;
        }

        if (currPlayer == audioSources.Length)
        {
            currPlayer = 0;
        }
    }
}
