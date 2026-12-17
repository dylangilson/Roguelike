using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;

public class AudioManager : MonoBehaviour {
    [SerializeField] List<AudioData> sfxList;
    [SerializeField] AudioSource musicPlayer;
    [SerializeField] AudioSource sfxPlayer;
    [SerializeField] float fadeDuration = 0.75f;

    AudioClip currentMusic;
    float originalMusicVolume;
    Dictionary<AudioID, AudioData> sfxLookup;

    public static AudioManager i { get; private set; }

    private void Awake() {
        i = this;
    }

    private void Start() {
        originalMusicVolume = musicPlayer.volume;

        sfxLookup = sfxList.ToDictionary(x => x.id);
    }
    
    public void PlaySfx(AudioClip clip, bool pauseMusic=false) {
        if (clip == null) {
            return;
        }

        if (pauseMusic) {
            musicPlayer.Pause();

            StartCoroutine(UnPauseMusic(clip.length));
        }

        sfxPlayer.PlayOneShot(clip);
    }

    public void PlaySfx(AudioID audioID, bool pauseMusic=false) {
        if (!sfxLookup.ContainsKey(audioID)) {
            return; 
        }

        var audioData = sfxLookup[audioID];

        PlaySfx(audioData.clip, pauseMusic); 
    }

    public void PlayMusic(AudioClip clip, bool loop=true, bool fade=false) {
        if (clip == null || clip == currentMusic) {
            return;
        }

        currentMusic = clip;
        
        StartCoroutine(PlayMusicAsync(clip, loop, fade));
    }

    private IEnumerator PlayMusicAsync(AudioClip clip, bool loop, bool fade) {
        if (fade) {
            yield return musicPlayer.DOFade(0, fadeDuration).WaitForCompletion();
        }

        musicPlayer.clip = clip;
        musicPlayer.loop = loop;

        musicPlayer.Play();

        if (fade) {
            yield return musicPlayer.DOFade(originalMusicVolume, fadeDuration).WaitForCompletion();
        }
    }

    private IEnumerator UnPauseMusic(float delay) {
        yield return new WaitForSeconds(delay);

        musicPlayer.volume = 0.0f;
        musicPlayer.UnPause();
        musicPlayer.DOFade(originalMusicVolume, fadeDuration);
    }
}

public enum AudioID { UI_SELECT, HIT, FAINT, EXPGAIN, ITEM_OBTAINED, POKEMON_OBTAINED }

[System.Serializable]
public class AudioData {
    public AudioID id; 
    public AudioClip clip;
}