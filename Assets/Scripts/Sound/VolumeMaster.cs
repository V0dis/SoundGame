using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeMaster : MonoBehaviour
{
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private AudioSlider _masterSlider;
    [SerializeField] private AudioSlider[] _otherSliders;

    private float MinVolumeDb = -80f;
    private float _dataMasterVolume;
    private float _minVolume = 0.01f;

    private void Start()
    {
        _dataMasterVolume = _masterSlider.Slider.value;
        
        foreach (var audioSlider in _otherSliders)
        {
            audioSlider.Slider.onValueChanged.AddListener(value => SetVolume(audioSlider.Group, value));
        }

        _masterSlider.Slider.onValueChanged.AddListener(value =>
        {
            if (_isMuted == false) 
                _dataMasterVolume = value;
            
            SetVolume(_masterSlider.Group, value);
        });
    }

    private void InitializeSliders()
    {
        
    }

    private bool _isMuted => _masterSlider.Slider.value <= _minVolume;
   
    public void ToggleMute()
    {
        if (_isMuted)
            _masterSlider.Slider.value = _dataMasterVolume;
        else
            _masterSlider.Slider.value = 0;
    }
    
    private void SetVolume(AudioMixerGroup audioMixerGroup, float linearValue)
    {
        if (_mixer == null) 
            return;
        
        if (linearValue <= _minVolume)
        {
            _mixer.SetFloat(audioMixerGroup.name, MinVolumeDb);
        }
        else
        {
            float dB = 20 * Mathf.Log10(linearValue);
            _mixer.SetFloat(audioMixerGroup.name, dB);
        }
    }
}