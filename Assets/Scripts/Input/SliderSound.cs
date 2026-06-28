using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SliderSound : MonoBehaviour
{
    private const float MinVolumeDb = -80f;
    private const float MinVolume = 0.01f;
    private const float AmplitudeToDbFactor = 20;
    
    [SerializeField] private Slider _slider;
    [SerializeField] private AudioMixerGroup _mixerGroup;
    
    private AudioPlayer _audioPlayer;
    
    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(SetVolume);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(SetVolume);
    }
    
    public void Initialize(AudioPlayer audioPlayer)
    {
        _audioPlayer = audioPlayer;
    }
    
    private void SetVolume(float linearValue)
    {
        AudioMixer _mixer = _mixerGroup.audioMixer;
        
        if (_mixer == null) 
            return;
        
        if (linearValue <= MinVolume)
        {
            _mixer.SetFloat(_mixerGroup.name, MinVolumeDb);
        }
        else
        {
            float dB = AmplitudeToDbFactor * Mathf.Log10(linearValue);
            _mixer.SetFloat(_mixerGroup.name, dB);
        }
    } 
}