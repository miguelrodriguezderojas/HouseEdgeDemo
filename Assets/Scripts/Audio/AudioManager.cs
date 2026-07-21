using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour, IGameSystem
{
    public static AudioManager Instance;

    private AudioSource audioSource;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator Initialize()
    {
        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        audioSource = GetComponent<AudioSource>();

        yield break;
    }

    public void PlayClipOneShot(AudioClip clip)
    {
        audioSource.loop = false;
        audioSource.PlayOneShot(clip);
    }
}
