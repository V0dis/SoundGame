using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ButtonOnOffVolume : MonoBehaviour
{
    [SerializeField] private VolumeMaster _volumeMaster;
    
    private void Awake()
    {
        if (TryGetComponent(out Button button))
        {
            button.onClick.AddListener(() => 
            {
                _volumeMaster.ToggleMute();
            });
        }
    }
}