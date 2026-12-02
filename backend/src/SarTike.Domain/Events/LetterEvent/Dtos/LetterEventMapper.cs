using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("SarTike.IntegrationTests")]

namespace SarTike.Domain.Events.LetterEvent.Dtos;

/// <summary>
/// Pure, side-effect-free formatting helpers for letter event audit records.
/// WHY: Separating pure transformations from I/O handlers makes them trivial to unit-test.
/// </summary>
internal static class LetterEventMapper
{
    public static string Changes(LetterStatus oldStatus, LetterStatus newStatus) =>
        $"Status: {oldStatus} -> {newStatus}";

    public static string? Changes(string? oldValue, string? newValue, string fieldName = "Status")
    {
        var oldClean = string.IsNullOrWhiteSpace(oldValue) ? null : oldValue.Trim();
        var newClean = string.IsNullOrWhiteSpace(newValue) ? null : newValue.Trim();

        if (oldClean is null && newClean is null)
        {
            return null;
        }

        return $"{fieldName}: {oldClean ?? "(none)"} -> {newClean ?? "(none)"}";
    }
}
