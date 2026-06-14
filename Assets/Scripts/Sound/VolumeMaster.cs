using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeMaster : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    [Space]
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;
    
    private float MinVolumeDb = -80f;
    private float _dataMasterVolume;
    private float _minVolume = 0.01f;

    private void Start()
    {
        _dataMasterVolume = _masterSlider.value;
    }

    private bool _isMuted => _masterSlider.value <= _minVolume;
    
    public void SetMusicVolume(float value) => SetVolume(AudioGroup.Music, value);
    public void SetSFXVolume(float value) => SetVolume(AudioGroup.SFX, value);

    public void SetMasterVolume(float value)
    {
        if (_isMuted == false)
            _dataMasterVolume = value;
        
        SetVolume(AudioGroup.Master, value);
    }
   
    public void ToggleMute()
    {
        if (_isMuted)
            _masterSlider.value = _dataMasterVolume;
        else
            _masterSlider.value = 0;
    }
    
    private void SetVolume(string parameterName, float linearValue)
    {
        if (mixer == null) 
            return;
        
        if (linearValue <= _minVolume)
        {
            mixer.SetFloat(parameterName, MinVolumeDb);
        }
        else
        {
            float dB = 20 * Mathf.Log10(linearValue);
            mixer.SetFloat(parameterName, dB);
        }
    }
}