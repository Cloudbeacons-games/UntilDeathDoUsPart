using UnityEngine;

public class audioManager : MonoBehaviour
{
    public AudioClip levelMusic;
    public AudioClip bossMusic;

    private void Start()
    {
        GetComponent<AudioSource>().clip = levelMusic;
        GetComponent<AudioSource>().Play();
    }

    public void PlayBossMusic()
    {
        GetComponent<AudioSource>().clip = bossMusic;
        GetComponent<AudioSource>().Play();
    }
}
