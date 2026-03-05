using UnityEngine;
using UnityEngine.UIElements;

public class WinMenuUI : MonoBehaviour
{

    public AudioClip winClip;
    private AudioSource audioSource;
    void OnEnable()
    {
   
        var root = GetComponent<UIDocument>().rootVisualElement;

        Label finalScoreLabel = root.Q<Label>("FinalScoreLabel");

        if (ScoreManager.instance != null)
        {
            finalScoreLabel.text = "Final Score: " + ScoreManager.instance.GetScore();
        }

        audioSource = gameObject.AddComponent<AudioSource>(); 
        audioSource.playOnAwake = false;
        audioSource.clip = winClip;

        audioSource.Play(); 



    }
}