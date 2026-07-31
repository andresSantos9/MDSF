using System;

/// <summary>
/// Immutable request describing a destination inside an immersive story.
/// </summary>
[Serializable]
public readonly struct StoryNavigationRequest
{
    public string BranchId { get; }
    public string ViewpointId { get; }

    public StoryNavigationRequest(
        string branchId,
        string viewpointId)
    {
        BranchId = branchId;
        ViewpointId = viewpointId;
    }

    public bool IsValid =>
        !string.IsNullOrWhiteSpace(BranchId) &&
        !string.IsNullOrWhiteSpace(ViewpointId);

    public override string ToString()
    {
        return $"{BranchId}/{ViewpointId}";
    }
}
