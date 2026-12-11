using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
public class UI : MonoBehaviour
{
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Pause()
    {
        Time.timeScale = 0f;
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void PlayLevel()
    {
        SceneManager.LoadScene("Level 1");
    }
}
