using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class StartMenu : MonoBehaviour
{
    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        Button startButton = root.Q<Button>("StartGame");

        startButton.clicked += StartGame;
    }

    void StartGame()
    {
        SceneManager.LoadScene("MainScene");
    }
}