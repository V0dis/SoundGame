using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Audio;

public class AudioLibrary : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private AudioMixerGroup _mixerGroupMusic;
    [SerializeField] private List<Audio> _audiosMusic = new List<Audio>();
    
    [Header("SFX")]
    [SerializeField] private AudioMixerGroup _mixerGroupSFX;
    [SerializeField] private List<Audio> _audiosSFX = new List<Audio>();
    
    private Dictionary<AudioID, Audio> _soundMap = new Dictionary<AudioID, Audio>();

    private void Awake()
    {
        if (_audiosMusic.Count != 0)
            BuildMap();
    }

    private void BuildMap()
    {
        foreach (Audio audio in _audiosMusic)
        {
            audio.SetMixerGroup(_mixerGroupMusic);
            _soundMap.TryAdd(audio.Type, audio);
        }

        foreach (Audio audio in _audiosSFX)
        {
            audio.SetMixerGroup(_mixerGroupSFX);
            _soundMap.TryAdd(audio.Type, audio);
        }
    }
    
    public bool TryGetAudio(AudioID id, out Audio audio)
    {
        return _soundMap.TryGetValue(id, out audio);
    }    
}