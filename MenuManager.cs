using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Panel Level")]
    public GameObject levelPanel;

    // Buka panel level
    public void OpenLevels()
    {
        levelPanel.SetActive(true);
    }

    // Tutup panel level
    public void CloseLevels()
    {
        levelPanel.SetActive(false);
    }

    // Load Level 1
    public void Level1()
    {
        SceneManager.LoadScene("Level1");
    }

    // Load Level 2
    public void Level2()
    {
        SceneManager.LoadScene("Level2");
    }

    // Load Level 3
    public void Level3()
    {
        SceneManager.LoadScene("Level3");
    }

    // Quit Game
    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("GAME KELUAR");
    }
}