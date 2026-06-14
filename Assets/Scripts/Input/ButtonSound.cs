using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    [SerializeField] private AudioID clickSound = AudioID.SFX_ButtonClick;
    
    private void Awake()
    {
        if (TryGetComponent(out Button button))
        {
            button.onClick.AddListener(() => 
            {
                if (AudioPlayer.Instance != null)
                {
                    AudioPlayer.Instance.StartSound(clickSound);
                }
            });
        }
    }
}