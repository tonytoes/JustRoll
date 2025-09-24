using UnityEngine;
using UnityEngine.UI;

public class Mute : MonoBehaviour
{
    private Sprite soundOnImage;
    public Sprite soundOffImage;
    public Button button;
    private bool isOn = false;

    public AudioSource audioSource;
    void Start()
    {
        soundOnImage = button.image.sprite; 
    }

    public void buttonCliked()
    {
        if(isOn)
        {
            button.image.sprite = soundOffImage;
            audioSource.mute = true;
            isOn = false;
        }
        else
        {
            button.image.sprite = soundOnImage;
            audioSource.mute = false;
            isOn = true;
        }   
    }
}
