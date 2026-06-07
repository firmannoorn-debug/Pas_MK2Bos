using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private void Start()
    {
        // Ambil setting suara yang terakhir disimpan
        AudioListener.volume = PlayerPrefs.GetFloat("SoundVolume", 1f);
    }

    public void SoundOnBtn()
    {
        AudioListener.volume = 1f;

        PlayerPrefs.SetFloat("SoundVolume", 1f);
        PlayerPrefs.Save();

        Debug.Log("Sound ON");
    }

    public void SoundOffBtn()
    {
        AudioListener.volume = 0f;

        PlayerPrefs.SetFloat("SoundVolume", 0f);
        PlayerPrefs.Save();

        Debug.Log("Sound OFF");
    }
}