namespace SarTike.Database;

/// <summary>
/// Lifecycle status of a letter as it moves through the post office.
/// Stored as a string in SQLite for human-readable inspection.
/// </summary>
public enum LetterStatus
{
    AcceptedByPostOffice,
    Delivered
}

/// <summary>
/// Distinct audit events recorded in the post-office history book.
/// Using an enum prevents duplicated magic strings across handlers and UI mappings.
/// </summary>
public enum AuditAction
{
    Sent,
    Delivered,
    Notified,
    Rejected
}
