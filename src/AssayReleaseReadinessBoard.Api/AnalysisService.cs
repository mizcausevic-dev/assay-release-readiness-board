namespace AssayReleaseReadinessBoard.Api;

public static class AnalysisService
{
    public static PostureReport Analyze(AssayExport payload)
    {
        var findings = new List<AssayFinding>();

        foreach (var snapshot in payload.Snapshots)
        {
            if (snapshot.SnapshotStatus == "STALE")
            {
                findings.Add(new AssayFinding(
                    "stale-assay-snapshot",
                    "medium",
                    snapshot.Name,
                    $"Snapshot \"{snapshot.Name}\" is stale and should be refreshed before lot release is asserted.",
                    snapshot.Owner
                ));
            }
        }

        foreach (var gap in payload.Gaps)
        {
            var code = gap.ControlFamily switch
            {
                "Evidence" => "evidence-packet-gap",
                "Calibration" => "instrument-calibration-gap",
                "Review" => "qa-review-gap",
                "Stability" => "stability-evidence-gap",
                "Variance" => "assay-variance-risk",
                "Release" => "release-attestation-gap",
                _ => "assay-gap"
            };

            findings.Add(new AssayFinding(
                code,
                gap.Severity,
                gap.Subject,
                gap.ObservedState,
                ResolveOwner(gap.ControlFamily)
            ));

            if (gap.HoursOpen > 24)
            {
                findings.Add(new AssayFinding(
                    "stale-gap-window",
                    gap.HoursOpen > 36 ? "medium" : "low",
                    gap.Subject,
                    $"Gap \"{gap.Subject}\" has remained open for {gap.HoursOpen} hours.",
                    ResolveOwner(gap.ControlFamily)
                ));
            }
        }

        var blocking = payload.Gaps.Count(g => g.BlocksRelease);
        var readinessRisks = payload.Gaps.Count(g => g.ControlFamily is "Evidence" or "Calibration" or "Stability");
        var releaseRisks = payload.Gaps.Count(g => g.ControlFamily is "Review" or "Release" or "Variance");

        return new PostureReport(
            payload.Snapshots.Count,
            payload.Snapshots.Count(s => s.SnapshotStatus == "CURRENT"),
            payload.Gaps.Count,
            blocking,
            readinessRisks,
            releaseRisks,
            findings,
            !findings.Any(f => f.Severity == "high")
        );
    }

    public static object Summary()
    {
        var report = Analyze(SampleData.Payload);

        return new
        {
            bundles = report.Snapshots,
            currentBundles = report.CurrentSnapshots,
            gaps = report.Gaps,
            blockingGaps = report.BlockingGaps,
            readinessRisks = report.ReadinessRisks,
            releaseRisks = report.ReleaseRisks,
            recommendation = "Close calibration freshness, stability evidence, and QA signoff before assay release."
        };
    }

    private static string ResolveOwner(string family) => family switch
    {
        "Evidence" => "Manufacturing QA",
        "Calibration" => "Assay Operations",
        "Review" => "Quality Systems",
        "Stability" => "Analytical Development",
        "Variance" => "Analytical Development",
        "Release" => "Quality Systems",
        _ => "Assay Operations"
    };
}
