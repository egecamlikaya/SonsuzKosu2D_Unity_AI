using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource jumpSound;
    public AudioSource gameOverSound;

    public void PlayJumpSound()
    {
        jumpSound.Play();
    }

    public void PlayGameOverSound()
    {
        gameOverSound.Play();
    }
}