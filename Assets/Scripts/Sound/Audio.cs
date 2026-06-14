using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class Audio
{
    [SerializeField] private AudioID _audioID;
    [SerializeField] private AudioClip _clip;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;
    [SerializeField] private bool _loop = false;
    
    private AudioMixerGroup _groupType;
    
    public AudioID AudioID => _audioID;
    public AudioMixerGroup MixerGroup => _groupType;
    public AudioClip Clip => _clip;
    public float Volume => _volume;
    public bool Loop => _loop;
    
    public void SetMixerGroup(AudioMixerGroup group) => _groupType = group;
}