namespace AssayReleaseReadinessBoard.Api;

public sealed record AssaySnapshot(
    string Id,
    string Name,
    string AssayLane,
    string Status,
    string SnapshotStatus,
    string Owner,
    int OpenBatches,
    int BlockedLots,
    DateTimeOffset CollectedAt
);

public sealed record ReadinessGap(
    string Id,
    string SnapshotId,
    string ControlFamily,
    string Severity,
    string Subject,
    string ExpectedState,
    string ObservedState,
    int HoursOpen,
    bool BlocksRelease
);

public sealed record LanePacket(
    string Id,
    string Lane,
    string Owner,
    string Status,
    string Focus,
    string NextAction,
    string Note
);

public sealed record ReleasePacket(
    string PacketId,
    string Lane,
    string Owner,
    string Status,
    int CompletenessScore,
    string Blocker,
    string DecisionNote,
    int LaunchWindowHours
);

public sealed record AssayExport(
    IReadOnlyList<AssaySnapshot> Snapshots,
    IReadOnlyList<ReadinessGap> Gaps
);

public sealed record AssayFinding(
    string Code,
    string Severity,
    string Subject,
    string Message,
    string Owner
);

public sealed record PostureReport(
    int Snapshots,
    int CurrentSnapshots,
    int Gaps,
    int BlockingGaps,
    int ReadinessRisks,
    int ReleaseRisks,
    IReadOnlyList<AssayFinding> Findings,
    bool Ok
);
