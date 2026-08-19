using UnityEngine;

/// <summary>
/// Keeps the global story infrastructure alive while narrative
/// scenes are loaded and unloaded.
///
/// This root should contain the XR rig, navigation manager,
/// radial menu and other global runtime systems.
/// </summary>
[DisallowMultipleComponent]
public sealed class PersistentStorySystem : MonoBehaviour
{
    private static PersistentStorySystem instance;

    public static PersistentStorySystem Instance =>
        instance;

    private void Awake()
    {
        if (instance != null &&
            instance != this)
        {
            Destroy(
                gameObject
            );

            return;
        }

        instance =
            this;

        DontDestroyOnLoad(
            gameObject
        );
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
