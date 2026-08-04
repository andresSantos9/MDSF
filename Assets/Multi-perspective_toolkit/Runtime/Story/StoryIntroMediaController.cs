using UnityEngine;

/// <summary>
/// Controls introduction media in the persistent bootstrap scene.
/// </summary>
[DisallowMultipleComponent]
public sealed class StoryIntroMediaController : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Media controller containing the introduction media.")]
    private StoryViewpointMediaController mediaController;

    [SerializeField]
    [Tooltip("Automatically start the introduction when the scene starts.")]
    private bool playOnStart = true;

    public bool IsPlaying =>
        mediaController != null &&
        mediaController.IsActive;

    private void Awake()
    {
        if (mediaController == null)
        {
            mediaController =
                GetComponent<StoryViewpointMediaController>();
        }
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayIntroduction();
        }
    }

    public void PlayIntroduction()
    {
        if (mediaController != null)
        {
            mediaController.EnterViewpoint();
        }
    }

    public void StopIntroduction()
    {
        if (mediaController != null)
        {
            mediaController.ExitViewpoint();
        }
    }
}