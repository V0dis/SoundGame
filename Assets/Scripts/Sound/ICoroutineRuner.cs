using System.Collections;
using UnityEngine;

public interface ICoroutineRuner
{
    Coroutine StartCoroutine(IEnumerator coroutine);
    
    void StopCoroutine(Coroutine coroutine);
}
