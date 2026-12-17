using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class RandomMedicGrowl : MonoBehaviour
{
    [SerializeField] private AudioClip growl;
    [SerializeField] private AudioMixerGroup output;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private bool playImmediately;
    [SerializeField, Min(0f)] private float minDelay = 3f;
    [SerializeField, Min(0f)] private float maxDelay = 6f;
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.1f;
    [SerializeField, Min(0f)] private float minDistance = 1f;
    [SerializeField, Min(0f)] private float maxDistance = 15f;

    private AudioSource source;

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = minDistance;
        source.maxDistance = Mathf.Max(minDistance, maxDistance);
        source.outputAudioMixerGroup = output;
        source.volume = volume;
        source.clip = growl;
    }

    private void OnEnable() => StartCoroutine(PlayGrowls());

    private IEnumerator PlayGrowls()
    {
        bool firstGrowl = true;
        while (growl != null)
        {
            if (!firstGrowl || !playImmediately)
                yield return new WaitForSeconds(Random.Range(Mathf.Max(0f, minDelay), Mathf.Max(minDelay, maxDelay)));
            firstGrowl = false;
            source.pitch = Random.Range(minPitch, maxPitch);
            source.Play();
            while (source.isPlaying) yield return null;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (source != null) source.Stop();
    }
}
