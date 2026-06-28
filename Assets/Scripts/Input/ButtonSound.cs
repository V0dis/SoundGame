using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    [SerializeField] private Audio _clickSound;
    [SerializeField] private Button _button;
    
    private AudioPlayer _audioPlayer;

    private void OnEnable()
    {
        _button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClick);
    }
    
    public void Initialize(AudioPlayer audioPlayer)
    {
        _audioPlayer = audioPlayer;
    }
    
    private void OnClick()
    { 
        _audioPlayer.StartSound(_clickSound);
    }
}