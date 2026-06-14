using UnityEngine;

public class BGM : MonoBehaviour
{
    [SerializeField] private AudioID _audioID;
    [SerializeField] private AudioPlayer _audioPlayer;

    private void Start()
    {
        _audioPlayer.StartSound(_audioID);
    }
}
