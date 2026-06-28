using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class Audio
{
    [SerializeField] private AudioClip _clip;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;
    [SerializeField] private bool _loop = false;
    [SerializeField] private AudioMixerGroup _groupType;
    
    public AudioMixerGroup MixerGroup => _groupType;
    public AudioClip Clip => _clip;
    public float Volume => _volume;
    public bool Loop => _loop;
}
    
