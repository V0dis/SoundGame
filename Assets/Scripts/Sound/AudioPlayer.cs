using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioPlayer : MonoBehaviour
{
    public static AudioPlayer Instance { get; private set; }
    
    [SerializeField] private AudioLibrary _library;
    [SerializeField] private AudioPool _pool;
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private float _checkAudio = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartSound(AudioID id)
    {
        AudioSource source = _pool.TryGetAudioSource();
        
        if (source == null)
            return;
        
        TrySetupAudioSource(source, id);
        
        source.Play();
        
        if (source.loop == false)
            StartCoroutine(CheckAudio(source));
    }
    
    private void TrySetupAudioSource(AudioSource source, AudioID id)
    {
        if (_library.TryGetAudio(id, out Audio audio))
        {
            source.volume = audio.Volume;
            source.loop = audio.Loop;
            source.clip = audio.Clip;
            source.outputAudioMixerGroup = audio.MixerGroup;
        }
    }
    
    private IEnumerator CheckAudio(AudioSource source)
    {
        WaitForSeconds wait = new WaitForSeconds(_checkAudio);

        while (source.isPlaying)
        {
            yield return wait;
        }
        
        _pool.ReturnAudioSource(source);
    }
}