using System.Collections;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] private AudioSource audioSourcePrefab;

    [SerializeField] private AudioClip[] backgroundMusic;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogError("Multiple SoundManager instances detected!");
            Destroy(gameObject);
        }
        StartCoroutine(PlayBackgroundMusic());
    }

    GameObject currentBGMusicClip;
    IEnumerator PlayBackgroundMusic()
    {
        if (backgroundMusic.Length == 0)
        {
            Debug.LogWarning("No background music available!");
            yield break;
        }

        AudioClip clip = backgroundMusic[Random.Range(0, backgroundMusic.Length)];

        PlaySound(clip, Vector3.zero, Settings.bgmusicVolume, true);

        yield return new WaitForSeconds(clip.length);

        PlayBackgroundMusic(); //start the coroutine again to play the next clip
    }
    public void ChangeBackgroundMusicVolumeDuringPlay()
    {
        if (currentBGMusicClip != null)
        {
            AudioSource audioSource = currentBGMusicClip.GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.volume = Settings.bgmusicVolume;
            }
        }
    }

    public void PlaySound(AudioClip clip, Vector3 position, float volume = 1f, bool saveBGMusicOBJ = false)
    {
        AudioSource audio = Instantiate(audioSourcePrefab, position, Quaternion.identity, this.transform);

        if(saveBGMusicOBJ) currentBGMusicClip = audio.gameObject;

        audio.clip = clip;
        audio.volume = volume;
        audio.Play();

        float clipLength = clip.length;
        Destroy(audio.gameObject, clipLength);
    }

}
