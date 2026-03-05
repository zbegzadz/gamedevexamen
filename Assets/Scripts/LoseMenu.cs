using UnityEngine;
using UnityEngine.UIElements;

public class LoseMenuUI : MonoBehaviour
{

    public AudioClip loseclip;
    private AudioSource audioSource;
    public AudioClip hitclip;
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
        audioSource.clip = loseclip;

        audioSource.Play();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.clip = hitclip;

        audioSource.Play();


    }
}