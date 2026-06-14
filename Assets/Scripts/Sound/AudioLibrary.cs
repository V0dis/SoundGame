using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Audio;

public class AudioLibrary : MonoBehaviour
{
    [SerializeField] private List<AudioGroup> _audios = new List<AudioGroup>();
    
    private Dictionary<AudioID, Audio> _soundMap = new Dictionary<AudioID, Audio>();

    private void Awake()
    {
        if (_audios.Count != 0)
            BuildMap();
    }

    private void BuildMap()
    {
        foreach (AudioGroup group in _audios)
        {
            foreach (Audio audio in group.Audios)
            {
                audio.SetMixerGroup(group.MixerGroup);
                _soundMap.TryAdd(audio.AudioID, audio);
            }
        }
    }
    
    public bool TryGetAudio(AudioID id, out Audio audio)
    {
        return _soundMap.TryGetValue(id, out audio);
    }    
}