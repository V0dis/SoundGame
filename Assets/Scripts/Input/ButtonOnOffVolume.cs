using UnityEngine;
using UnityEngine.UI;

public class ButtonOnOffVolume : MonoBehaviour
{
    private void Awake()
    {
        if (TryGetComponent(out Button button))
        {
            button.onClick.AddListener(() => 
            {
                AudioListener.volume = AudioListener.volume == 0 ? 1 : 0;
            });
        }
    }
}