using System.Collections;
using UnityEngine;

public class AudioPlayer
{
    private AudioPool _pool;
    private ICoroutineRuner _coroutineRuner;

    public AudioPlayer(AudioPool pool, ICoroutineRuner coroutineRuner)
    {
        _pool = pool;
        _coroutineRuner = coroutineRuner;
    }
    
    public void StartSound(Audio audio)
    {
        AudioSource source = _pool.TryGetAudioSource();
        
        if (source == null)
            return;
        
        TrySetupAudioSource(source, audio);
        
        source.Play();
        
        if (source.loop == false)
            _coroutineRuner.StartCoroutine(DisableAfterPlay(source));
    }
    
    private void TrySetupAudioSource(AudioSource source, Audio audio)
    {
        source.volume = audio.Volume;
        source.loop = audio.Loop;
        source.clip = audio.Clip;
        source.outputAudioMixerGroup = audio.MixerGroup;
    }

    private IEnumerator DisableAfterPlay(AudioSource source)
    {
        float time = source.clip.length;
        
        yield return new WaitForSeconds(time);
        
        _pool.ReturnAudioSource(source);
    }
}