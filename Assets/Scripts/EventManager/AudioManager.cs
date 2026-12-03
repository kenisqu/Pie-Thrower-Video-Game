using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioClip footstepSound;
    public AudioClip jumpSound;

    private Dictionary<Transform, AudioSource> characterAudioSources = new Dictionary<Transform, AudioSource>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegisterCharacter(Transform character)
    {
        if (!characterAudioSources.ContainsKey(character))
        {
            AudioSource audioSource = character.gameObject.AddComponent<AudioSource>();
            ConfigureAudioSource(audioSource);
            characterAudioSources[character] = audioSource;
        }
    }

    private void ConfigureAudioSource(AudioSource audioSource)
    {
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = 15f;
    }

    public void PlayFootstep(Transform character)
    {
        PlaySound(character, footstepSound, 3f, 7f); // pitch, volume 
    }

    public void PlayJump(Transform character)
    {
        PlaySound(character, jumpSound, 2f, 7f); // pitch, volume 
    }

    private void PlaySound(Transform character, AudioClip clip, float pitch, float volumeMultiplier)
    {
        if (characterAudioSources.TryGetValue(character, out AudioSource audioSource))
        {
            if (clip != null)
            {
                audioSource.pitch = pitch;
                audioSource.PlayOneShot(clip, volumeMultiplier);
            }
            else
            {
                Debug.Log("Audio clip is null.");
            }
        }
        else
        {
            Debug.Log("Character is not registered with AudioManager.");
        }
    }
}