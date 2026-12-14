using UnityEngine;

[CreateAssetMenu(
    fileName = "SnowFootsteps",
    menuName = "TIF/Audio/Footstep Sound Set"
)]
public class FootstepSoundSet : ScriptableObject
{
    [Header("Footstep Sounds")]
    [SerializeField] private AudioClip[] clips;

    public AudioClip[] Clips => clips;
}