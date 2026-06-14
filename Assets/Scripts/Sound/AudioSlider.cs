using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[System.Serializable]
public class AudioSlider
{
    [SerializeField] private Slider _slider;
    [SerializeField] private AudioMixerGroup _group;
    
    public Slider Slider => _slider;
    public AudioMixerGroup Group => _group;
}