using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
 
    public void StartGame()
    {
        SceneManager.LoadScene("MainScene");
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

