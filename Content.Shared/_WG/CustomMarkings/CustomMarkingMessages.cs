namespace Content.Shared._WG.CustomMarkings;

/// <summary>The saved entry, or a loc id saying why it wasn't saved. WG-PORT(CustomMarkings): never sent here.</summary>
public sealed class CustomMarkingSaveResultEvent(int request, CustomMarkingEntry? entry, string? previousHash, string? error)
{
    public readonly int Request = request;
    public readonly CustomMarkingEntry? Entry = entry;

    /// <summary>The art the entry had before this save, when the save replaced it.</summary>
    public readonly string? PreviousHash = previousHash;

    public readonly string? Error = error;
}
