
using UnityEngine;

public class NPCFootstepAudio : MonoBehaviour
{
    [Header("Sound Library")]
    [SerializeField] private FootstepSoundSet soundSet;

    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Sound Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.6f;

    [Header("Animation Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float minAnimationWeight = 0.3f;

    [Min(0f)]
    [SerializeField] private float minStepInterval = 0.08f;

    private int lastClipIndex = -1;
    private float lastStepTime = float.NegativeInfinity;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogWarning(
                $"NPCFootstepAudio: AudioSource missing on {name}",
                this
            );
        }
    }

    // Called by Animation Event.
    public void Footstep(AnimationEvent animationEvent)
    {
        if (soundSet == null || audioSource == null)
            return;

        AudioClip[] clips = soundSet.Clips;

        if (clips == null || clips.Length == 0)
            return;

        // Ignore events from animations with low blend weight.
        if (animationEvent != null &&
            animationEvent.animatorClipInfo.weight < minAnimationWeight)
        {
            return;
        }

        // Prevent duplicate footsteps.
        if (Time.time - lastStepTime < minStepInterval)
            return;

        // Select a random clip, excluding the previous one.
        int clipIndex = GetRandomClipIndex(clips.Length);

        AudioClip clip = clips[clipIndex];

        if (clip == null)
            return;

        lastClipIndex = clipIndex;
        lastStepTime = Time.time;

        audioSource.PlayOneShot(clip, volume);
    }

    private int GetRandomClipIndex(int clipCount)
    {
        if (clipCount == 1)
            return 0;

        // First footstep: select any sound.
        if (lastClipIndex < 0 || lastClipIndex >= clipCount)
            return Random.Range(0, clipCount);

        // Exclude the previously played sound.
        int index = Random.Range(0, clipCount - 1);

        if (index >= lastClipIndex)
            index++;

        return index;
    }
}
