using UnityEngine;

/// <summary>
/// Keeps the story navigation menu alive across scene changes.
///
/// Attach this component to the root GameObject that contains the Canvas,
/// radial menu and, optionally, the EventSystem.
/// </summary>
[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
public sealed class PersistentStoryMenu : MonoBehaviour
{
    private static PersistentStoryMenu instance;

    /// <summary>
    /// Current persistent story-menu instance.
    /// </summary>
    public static PersistentStoryMenu Instance => instance;

    private void Awake()
    {
        /*
         * Prevent duplicate persistent menus if another scene contains
         * an instance of the same menu.
         */
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        /*
         * DontDestroyOnLoad must be used on a root GameObject.
         * Detach this object if it was accidentally placed under
         * another scene object.
         */
        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        /*
         * Preserve this GameObject and all of its children when
         * another scene is loaded.
         */
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}