using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    [SerializeField] private Audio audio;
    
    public void Initialize(AudioPlayer audioPlayer)
    {
        audioPlayer.StartSound(audio);
    }
}