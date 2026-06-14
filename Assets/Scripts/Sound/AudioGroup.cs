using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class AudioGroup
{
    [SerializeField] private AudioMixerGroup _mixerGroup;
    [SerializeField] private List<Audio> _audios = new List<Audio>();
    
    public AudioMixerGroup MixerGroup => _mixerGroup;
    public List<Audio> Audios => _audios;
}