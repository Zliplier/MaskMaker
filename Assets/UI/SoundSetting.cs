using System;
using UnityEngine;
using UnityEngine.UI;
using Zlipacket.CoreZlipacket.Audio;

namespace UI
{
    public class SoundSetting : MonoBehaviour
    {
        public MixerManager mixer => MixerManager.Instance;

        public Slider masterVolumeSlider;
        public Slider musixVolumeSlider;
        public Slider soundFXVolumeSlider;
        //public Slider voiceVolumeSlider;
        
        private void Start()
        {
            masterVolumeSlider.value = MasterVolume;
            musixVolumeSlider.value = MusicVolume;
            soundFXVolumeSlider.value = SoundFXVolume;
        }
        
        public float MasterVolume => mixer.MasterVolume;
        public float MusicVolume => mixer.MusicVolume;
        public float SoundFXVolume => mixer.SoundFXVolume;
        public float VoiceVolume => mixer.VoiceVolume;
        
        public void SetMasterVolume(float volume) => mixer.SetMasterVolume(volume);

        public void SetMusicVolume(float volume) => mixer.SetMusicVolume(volume);

        public void SetSoundFXVolume(float volume) => mixer.SetSoundFXVolume(volume);
        
        public void SetVoiceVolume(float volume) => mixer.SetVoiceVolume(volume);
        
        
    }
}