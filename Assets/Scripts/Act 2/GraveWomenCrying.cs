using UnityEngine;
using UnityEngine.Audio;

public class GraveWomenCrying : MonoBehaviour
{
    [SerializeField] private AudioClip cryingClip;
    [SerializeField] private AudioMixerGroup output;
    [SerializeField, Range(0f, 1f)] private float volume = 0.04f;
    [SerializeField, Min(0f)] private float minDistance = 1f;
    [SerializeField, Min(0f)] private float maxDistance = 6f;

    private void Start()
    {
        if (cryingClip == null) return;

        foreach (RandomFrozenPose woman in GetComponentsInChildren<RandomFrozenPose>(true))
        {
            AudioSource source = woman.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = cryingClip;
            source.outputAudioMixerGroup = output;
            source.volume = volume;
            source.loop = true;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = minDistance;
            source.maxDistance = Mathf.Max(minDistance, maxDistance);
            if (cryingClip.samples > 0) source.timeSamples = Random.Range(0, cryingClip.samples);
            source.Play();
        }
    }
}
