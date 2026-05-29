namespace AssayReleaseReadinessBoard.Api;

public static class SampleData
{
    public static readonly AssayExport Payload = new(
        Snapshots:
        [
            new(
                "assay-core",
                "Core assay readiness snapshot",
                "Lot qualification lane",
                "WATCH",
                "CURRENT",
                "Manufacturing QA",
                9,
                3,
                DateTimeOffset.Parse("2026-05-28T15:10:00Z")
            ),
            new(
                "assay-release",
                "Release package snapshot",
                "Final release lane",
                "CRITICAL",
                "STALE",
                "Quality Systems",
                5,
                2,
                DateTimeOffset.Parse("2026-05-26T09:00:00Z")
            )
        ],
        Gaps:
        [
            new(
                "gap-batch-record",
                "assay-core",
                "Evidence",
                "high",
                "Batch record evidence packet",
                "Every lot carries a signed batch record packet through release review.",
                "One release candidate is missing a signed batch record appendices bundle after handoff from manufacturing review.",
                20,
                true
            ),
            new(
                "gap-calibration",
                "assay-release",
                "Calibration",
                "high",
                "LC-MS calibration artifact",
                "Release-critical instruments retain fresh calibration artifacts inside the approved review window.",
                "The current release lane depends on a calibration artifact that is outside the freshness window.",
                38,
                true
            ),
            new(
                "gap-qa-review",
                "assay-release",
                "Review",
                "high",
                "QA lot-release checklist",
                "QA review packets remain complete before release attestation.",
                "The release checklist is missing final QA signoff and one exception rationale.",
                27,
                true
            ),
            new(
                "gap-stability",
                "assay-core",
                "Stability",
                "medium",
                "Stability evidence bridge",
                "Stability observations stay linked to the release packet for each lot.",
                "One stability summary was not attached to the current release packet and needs rerouting.",
                19,
                false
            ),
            new(
                "gap-variance",
                "assay-core",
                "Variance",
                "medium",
                "Assay yield variance",
                "Lot yield stays inside the accepted assay envelope before release escalation.",
                "A release candidate drifted beyond the expected assay yield band and needs analytical review.",
                14,
                false
            ),
            new(
                "gap-release-packet",
                "assay-release",
                "Release",
                "high",
                "Release attestation packet",
                "Release packets remain complete before commercial or clinical handoff.",
                "The release attestation packet is missing one reviewer signature and one linked evidence proof.",
                17,
                true
            )
        ]
    );

    public static readonly IReadOnlyList<LanePacket> AssayLane =
    [
        new(
            "batch-evidence",
            "Batch evidence lane",
            "Manufacturing QA",
            "red",
            "Batch packet continuity, custody, and release-document completeness",
            "Restore the missing batch appendices bundle before release review continues.",
            "Evidence continuity is not strong enough for an assay lot release."
        ),
        new(
            "instrument-readiness",
            "Instrument readiness lane",
            "Assay Operations",
            "red",
            "Calibration freshness, instrument drift, and final release dependencies",
            "Refresh the stale calibration artifact and rerun the readiness dependency check.",
            "One calibration artifact is blocking a credible release posture."
        ),
        new(
            "stability-watch",
            "Stability and variance lane",
            "Analytical Development",
            "yellow",
            "Stability evidence, yield variance, and second-pass assay review",
            "Close the missing stability bridge and route the yield variance packet into analytical review.",
            "Variance is recoverable if analytical review lands in the next window."
        ),
        new(
            "release-board",
            "Final release lane",
            "Quality Systems",
            "red",
            "QA signoff, attestation completeness, and release-packet timing",
            "Close the missing reviewer signature and evidence-link gaps before release.",
            "The final release packet is still incomplete."
        )
    ];

    public static readonly IReadOnlyList<ReleasePacket> ReleasePackets =
    [
        new(
            "ARB-12",
            "Core assay release packet",
            "Quality Systems",
            "red",
            57,
            "Batch evidence packet and QA signature are still missing.",
            "Do not release until batch evidence continuity and QA signoff are complete.",
            8
        ),
        new(
            "ARB-18",
            "Instrument readiness checkpoint",
            "Assay Operations",
            "red",
            62,
            "The current lot still depends on a stale calibration artifact.",
            "Block release and reroute this lot through instrument readiness review.",
            11
        ),
        new(
            "ARB-21",
            "Variance review packet",
            "Analytical Development",
            "yellow",
            76,
            "Analytical variance review is still open on one yield packet.",
            "Release can recover if the variance review closes in the next cycle.",
            15
        ),
        new(
            "ARB-27",
            "Stability evidence bridge",
            "Manufacturing QA",
            "yellow",
            72,
            "The stability summary still needs to be attached to the release packet.",
            "Readiness is recoverable if the evidence bridge closes before the next checkpoint.",
            19
        )
    ];
}
