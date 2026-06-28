using UnityEngine;

public class Bootstraper : MonoBehaviour, ICoroutineRuner
{
    [SerializeField] private AudioPool _pool;
    [SerializeField] private BackgroundMusic _music;
    [SerializeField] private ButtonSound[] _buttons;
    [SerializeField] private SliderSound[] _sliders;

    private void Awake()
    {
        AudioPlayer audioPlayer = new AudioPlayer(_pool, this);
        
        _music.Initialize(audioPlayer);

        for (int i = 0; i < _buttons.Length; i++)
        {
            _buttons[i].Initialize(audioPlayer);
        }
        
        for (int i = 0; i < _sliders.Length; i++)
        {
            _sliders[i].Initialize(audioPlayer);
        }
    }
}
