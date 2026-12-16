using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class ChurchCutsceneAudio : MonoBehaviour
{
    [SerializeField] private AudioClip earthquake;
    [SerializeField] private AudioClip churchCollapse;
    [SerializeField] private AudioClip bell;
    [SerializeField] private AudioMixerGroup output;
    [SerializeField, Range(0f, 1f)] private float earthquakeVolume = 1f;
    [SerializeField] private AnimationCurve earthquakeVolumeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField, Range(0f, 100f)] private float collapseTimePercent = 60f;
    [SerializeField, Range(0f, 100f)] private float bellTimePercent = 60f;
    [SerializeField, Range(0f, 1f)] private float collapseVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float bellVolume = 1f;

    private PlayableDirector director;
    private AudioSource rumbleSource;
    private AudioSource effectsSource;
    private bool collapsePlayed;
    private bool bellPlayed;

    private void Awake()
    {
        director = GetComponent<PlayableDirector>();
        rumbleSource = gameObject.AddComponent<AudioSource>();
        effectsSource = gameObject.AddComponent<AudioSource>();
        rumbleSource.playOnAwake = false;
        rumbleSource.loop = true;
        rumbleSource.outputAudioMixerGroup = output;
        effectsSource.playOnAwake = false;
        effectsSource.outputAudioMixerGroup = output;
    }

    private void OnEnable()
    {
        director.played += OnPlayed;
        director.stopped += OnStopped;
    }

    private void OnPlayed(PlayableDirector source)
    {
        collapsePlayed = false;
        bellPlayed = false;
        effectsSource.Stop();
        rumbleSource.Stop();
        rumbleSource.clip = earthquake;
        rumbleSource.volume = 0f;
        if (earthquake != null) rumbleSource.Play();
        UpdateAudio();
    }

    private void Update()
    {
        if (director.state == PlayState.Playing) UpdateAudio();
    }

    private void UpdateAudio()
    {
        if (director.duration <= 0) return;
        float progress = Mathf.Clamp01((float)(director.time / director.duration));
        rumbleSource.volume = Mathf.Clamp01(earthquakeVolumeCurve.Evaluate(progress) * earthquakeVolume);
        if (!collapsePlayed && progress >= collapseTimePercent / 100f)
        {
            collapsePlayed = true;
            if (churchCollapse != null) effectsSource.PlayOneShot(churchCollapse, collapseVolume);
        }
        if (!bellPlayed && progress >= bellTimePercent / 100f)
        {
            bellPlayed = true;
            if (bell != null) effectsSource.PlayOneShot(bell, bellVolume);
        }
    }

    private void OnStopped(PlayableDirector source)
    {
        rumbleSource.Stop();
        effectsSource.Stop();
    }

    private void OnDisable()
    {
        director.played -= OnPlayed;
        director.stopped -= OnStopped;
        rumbleSource.Stop();
        effectsSource.Stop();
    }
}
