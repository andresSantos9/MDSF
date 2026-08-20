/// <summary>
/// Runtime-only progress state for a story viewpoint.
/// The state is intentionally not persisted between application sessions.
/// </summary>
public enum StoryViewpointProgress
{
    NotVisited = 0,
    Partial = 1,
    Completed = 2
}
