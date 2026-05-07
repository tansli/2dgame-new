using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    private AudioSource finishiSound;
    private bool levelCompleted = false;
    private void Start()
    {
        finishiSound = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "player" && !levelCompleted)
        {
            finishiSound.Play();
            levelCompleted = true;
            Invoke("CompetedLevel", 2f);
        }
    }
    private void CompetedLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
