using UnityEngine;
using UnityEngine.SceneManagement;

public class PialaFinish : MonoBehaviour
{
    public string nextLevel;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("LEVEL SELESAI!");

            SceneManager.LoadScene(nextLevel);
        }
    }
}