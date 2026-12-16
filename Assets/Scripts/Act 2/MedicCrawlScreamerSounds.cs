using UnityEngine;
using UnityEngine.AI;

/// <summary>Plays the crawling loop and a 2D scare at a chosen point on the route.</summary>
public sealed class MedicCrawlScreamerSounds : MonoBehaviour
{
    [SerializeField] private AudioSource crawlSource;
    [SerializeField] private AudioSource screamerSource;
    [Tooltip("Percentage of the route completed before the screamer plays. 0 plays at spawn.")]
    [Range(0f, 100f)] [SerializeField] private float screamerRoutePercent;

    private NavMeshAgent agent;
    private float initialDistance;
    private bool played;
    private bool running;

    public void Begin(NavMeshAgent routeAgent)
    {
        agent = routeAgent;
        initialDistance = -1f;
        played = false;
        running = true;
        if (crawlSource != null && crawlSource.clip != null)
            crawlSource.Play();
        if (screamerRoutePercent <= 0f)
            PlayScreamer();
    }

    private void Update()
    {
        if (!running || played || agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh
            || agent.pathPending || agent.pathStatus != NavMeshPathStatus.PathComplete
            || float.IsInfinity(agent.remainingDistance))
            return;
        if (initialDistance < 0f)
            initialDistance = agent.remainingDistance;
        float length = Mathf.Max(0f, initialDistance - agent.stoppingDistance);
        float remaining = Mathf.Max(0f, agent.remainingDistance - agent.stoppingDistance);
        float percent = length > 0.001f ? 100f * (1f - remaining / length) : 100f;
        if (percent >= screamerRoutePercent)
            PlayScreamer();
    }

    public void Complete()
    {
        if (running && !played)
            PlayScreamer();
    }

    private void PlayScreamer()
    {
        played = true;
        if (screamerSource != null && screamerSource.clip != null)
            screamerSource.Play();
    }

    public void End()
    {
        running = false;
        if (crawlSource != null)
            crawlSource.Stop();
        // The character may disappear before the 2D clip has finished.
        if (screamerSource != null && screamerSource.isPlaying && screamerSource.clip != null)
        {
            GameObject tail = new GameObject("Screamer sound");
            AudioSource source = tail.AddComponent<AudioSource>();
            source.clip = screamerSource.clip;
            source.outputAudioMixerGroup = screamerSource.outputAudioMixerGroup;
            source.volume = screamerSource.volume;
            source.pitch = screamerSource.pitch;
            source.spatialBlend = 0f;
            source.timeSamples = screamerSource.timeSamples;
            source.Play();
            Destroy(tail, source.clip.length / Mathf.Max(0.01f, Mathf.Abs(source.pitch)) + 0.1f);
            screamerSource.Stop();
        }
    }
}
