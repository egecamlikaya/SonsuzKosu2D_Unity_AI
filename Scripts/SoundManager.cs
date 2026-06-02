using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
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