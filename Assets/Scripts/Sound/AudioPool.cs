using UnityEngine;
using System.Collections.Generic;

public class AudioPool : MonoBehaviour
{
    [SerializeField] private int _poolSize = 10;

    private Stack<AudioSource> _availableSources = new Stack<AudioSource>();

    private void Awake()
    {
        if (_poolSize > 0)
            InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < _poolSize; i++)
            _availableSources.Push(CreateAudioSource());
    }

    private AudioSource CreateAudioSource()
    {
        GameObject gameObject = new GameObject("Pooled Audio");
        gameObject.transform.SetParent(transform);
        gameObject.SetActive(false);
        
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }

    public void ReturnAudioSource(AudioSource source)
    {
        source.Stop();
        source.gameObject.SetActive(false);
        _availableSources.Push(source);
    }

    public AudioSource TryGetAudioSource()
    {
        if (_availableSources.Count == 0)
        {
            _availableSources.Push(CreateAudioSource());
        }
        
        AudioSource source = _availableSources.Pop();
        source.gameObject.SetActive(true);
        
        return source;
    }
}
