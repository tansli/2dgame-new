using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static AllControl;
public class FallDeath : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "player")
        {
            if(GameManager.Instance != null)
            {
                GameManager.Instance.score = 0;
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
