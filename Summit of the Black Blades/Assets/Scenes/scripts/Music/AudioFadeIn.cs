using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioFadeIn : MonoBehaviour
{
    public float minVolume = 0f;
    public float maxVolume = 1f;
    public float fadeDuration = 2f;

    private AudioSource audioSource;
    private float timer = 0f;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = minVolume;
    }

    void OnEnable()
    {
        timer = 0f;

        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    void Update()
    {
        if (audioSource.volume >= maxVolume) return;

        timer += Time.deltaTime;
        float t = timer / fadeDuration;

        audioSource.volume = Mathf.Lerp(minVolume, maxVolume, t);
    }
}