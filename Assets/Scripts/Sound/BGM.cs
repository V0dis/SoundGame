using UnityEngine;

public class BGM : MonoBehaviour
{
    [SerializeField] private AudioID _audioID;

    private void Start()
    {
            AudioPlayer.Instance.StartSound(_audioID);
    }
}
