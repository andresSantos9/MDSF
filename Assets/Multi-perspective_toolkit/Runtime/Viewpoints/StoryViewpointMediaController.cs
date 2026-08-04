using System;
using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// Starts and completely resets media associated with one story viewpoint.
///
/// Entering the viewpoint starts all assigned media from the beginning.
/// Exiting the viewpoint stops all media and restores its initial state so
/// that the complete sequence restarts when the user enters again.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryViewpointMediaController : MonoBehaviour
{
    /// <summary>
    /// Configuration for one Animator controlled by the viewpoint.
    /// </summary>
    [Serializable]
    private sealed class AnimatorMedia
    {
        [Tooltip("Animator controlled by this viewpoint.")]
        public Animator animator;

        [Tooltip(
            "State played from the beginning when entering the viewpoint. " +
            "Leave empty to use the Animator Controller's default state."
        )]
        public string enterState;

        [Tooltip(
            "State restored when exiting the viewpoint. Leave empty to reset " +
            "the Animator Controller to its default state."
        )]
        public string resetState;

        [Tooltip("Animator layer used by the enter and reset states.")]
        public int layer;
    }

    [Header("Audio")]

    [SerializeField]
    [Tooltip(
        "Audio sources played from the beginning when the viewpoint " +
        "becomes active."
    )]
    private AudioSource[] audioSources;

    [Header("Animations")]

    [SerializeField]
    [Tooltip(
        "Animator configurations started on entry and reset completely " +
        "on exit."
    )]
    private AnimatorMedia[] animatorMedia;

    [Header("Timelines")]

    [SerializeField]
    [Tooltip(
        "Timeline PlayableDirectors played from time zero when entering " +
        "the viewpoint."
    )]
    private PlayableDirector[] playableDirectors;

    [Header("Particles")]

    [SerializeField]
    [Tooltip(
        "Particle systems restarted when entering and cleared when exiting."
    )]
    private ParticleSystem[] particleSystems;

    [Header("Objects")]

    [SerializeField]
    [Tooltip(
        "Optional GameObjects enabled while the viewpoint is active and " +
        "disabled when it is exited."
    )]
    private GameObject[] activeObjects;

    [Header("Initial State")]

    [SerializeField]
    [Tooltip(
        "Reset and disable assigned media during Awake so that nothing " +
        "starts before the viewpoint is explicitly entered."
    )]
    private bool initializeAsInactive = true;

    /// <summary>
    /// Indicates whether this viewpoint's media is currently active.
    /// </summary>
    public bool IsActive { get; private set; }

    private void Awake()
    {
        if (initializeAsInactive)
        {
            ResetAllMedia();
        }
    }

    /// <summary>
    /// Starts all assigned media from the beginning.
    /// </summary>
    public void EnterViewpoint()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;

        ActivateObjects();
        StartAnimatorsFromBeginning();
        StartAudioFromBeginning();
        StartTimelinesFromBeginning();
        StartParticlesFromBeginning();
    }

    /// <summary>
    /// Stops all media and restores its initial state.
    /// </summary>
    public void ExitViewpoint()
    {
        IsActive = false;
        ResetAllMedia();
    }

    /// <summary>
    /// Forces every assigned media object back to its initial state.
    /// </summary>
    public void ResetAllMedia()
    {
        StopAndResetAudio();
        StopAndResetTimelines();
        StopAndClearParticles();
        StopAndResetAnimators();
        DeactivateObjects();
    }

    private void StartAudioFromBeginning()
    {
        if (audioSources == null)
        {
            return;
        }

        foreach (AudioSource source in audioSources)
        {
            if (source == null)
            {
                continue;
            }

            source.Stop();
            source.time = 0f;
            source.Play();
        }
    }

    private void StopAndResetAudio()
    {
        if (audioSources == null)
        {
            return;
        }

        foreach (AudioSource source in audioSources)
        {
            if (source == null)
            {
                continue;
            }

            source.Stop();
            source.time = 0f;
        }
    }

    private void StartAnimatorsFromBeginning()
    {
        if (animatorMedia == null)
        {
            return;
        }

        foreach (AnimatorMedia media in animatorMedia)
        {
            if (media == null || media.animator == null)
            {
                continue;
            }

            Animator animator = media.animator;
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);

            if (!string.IsNullOrWhiteSpace(media.enterState))
            {
                animator.Play(
                    media.enterState,
                    media.layer,
                    0f
                );

                animator.Update(0f);
            }
        }
    }

    private void StopAndResetAnimators()
    {
        if (animatorMedia == null)
        {
            return;
        }

        foreach (AnimatorMedia media in animatorMedia)
        {
            if (media == null || media.animator == null)
            {
                continue;
            }

            Animator animator = media.animator;

            /*
             * The Animator must be enabled while its initial state is restored.
             */
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);

            if (!string.IsNullOrWhiteSpace(media.resetState))
            {
                animator.Play(
                    media.resetState,
                    media.layer,
                    0f
                );

                animator.Update(0f);
            }

            /*
             * Disable after resetting so the pose remains at the initial state
             * until the viewpoint is entered again.
             */
            animator.enabled = false;
        }
    }

    private void StartTimelinesFromBeginning()
    {
        if (playableDirectors == null)
        {
            return;
        }

        foreach (PlayableDirector director in playableDirectors)
        {
            if (director == null)
            {
                continue;
            }

            director.Stop();
            director.time = 0d;
            director.Evaluate();
            director.Play();
        }
    }

    private void StopAndResetTimelines()
    {
        if (playableDirectors == null)
        {
            return;
        }

        foreach (PlayableDirector director in playableDirectors)
        {
            if (director == null)
            {
                continue;
            }

            director.Stop();
            director.time = 0d;
            director.Evaluate();
        }
    }

    private void StartParticlesFromBeginning()
    {
        if (particleSystems == null)
        {
            return;
        }

        foreach (ParticleSystem particleSystem in particleSystems)
        {
            if (particleSystem == null)
            {
                continue;
            }

            particleSystem.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            particleSystem.Play(true);
        }
    }

    private void StopAndClearParticles()
    {
        if (particleSystems == null)
        {
            return;
        }

        foreach (ParticleSystem particleSystem in particleSystems)
        {
            if (particleSystem == null)
            {
                continue;
            }

            particleSystem.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    private void ActivateObjects()
    {
        if (activeObjects == null)
        {
            return;
        }

        foreach (GameObject target in activeObjects)
        {
            if (target != null)
            {
                target.SetActive(true);
            }
        }
    }

    private void DeactivateObjects()
    {
        if (activeObjects == null)
        {
            return;
        }

        foreach (GameObject target in activeObjects)
        {
            if (target != null && target != gameObject)
            {
                target.SetActive(false);
            }
        }
    }
}