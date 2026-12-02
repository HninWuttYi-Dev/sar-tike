namespace SarTike.Database;

/// <summary>
/// Generates compact 12-character IDs in application code.
/// WHY: Creating the ID before SaveChangesAsync means handlers can reference
/// the letter's TargetId in the same single unit-of-work transaction.
/// </summary>
public static class IdGenerator
{
    public static string NewId() => Guid.NewGuid().ToString("N")[..12];
}
