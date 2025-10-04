using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Slider _musicSlider, _sfxSilder;
    public void ToggleMusic()
    {
        AudioManager.Instance.ToggleMusic();

    }
    public void ToggleSFX()
    {
        AudioManager.Instance.MusiVolume(_musicSlider.value);

    }
    public void MusicVolume()
    {
        AudioManager.Instance.MusiVolume(_musicSlider.value);
    }
    public void SFXvolume()
    {
        AudioManager.Instance.SFXvolume(_sfxSilder.value);
    }
}
