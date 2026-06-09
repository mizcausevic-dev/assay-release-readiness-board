# assay-release-readiness-board

Biotech / diagnostics operator surface in C# for keeping assay release packets, calibration freshness, stability evidence, variance review, and QA signoff in one readable control plane.

## Why this matters

Biotech teams do not need another vague compliance landing page. They need a board that keeps batch evidence, calibration freshness, stability attachments, analytical variance, and final release attestation visible together before weak packets reach downstream handoff.

This repo is the public proof surface for that pattern:

- `Hosted preview planned` for a browser-based assay release-readiness board
- `Embedded by engagement` for teams that need the routing model inside a regulated assay or lot-release workflow

## Product depth

Assay Release Readiness Board turns release evidence into a QA-safe decision packet. It gives quality systems, assay operations, analytical development, manufacturing QA, and executive reviewers one shared surface before calibration gaps, stability evidence drift, variance findings, or incomplete release signoff delay the next lot handoff.

- Non-technical leaders see which release packets are unsafe to advance and what evidence is missing.
- Technical and quality teams see the data contract: assay lanes, readiness gates, variance watch, release packets, owners, and verification status.
- go-to-market teams can explain regulated workflow discipline, faster packet repair, and audit-readable release posture without overclaiming compliance.

## What these repos have in common

- **Risk, owner, proof, next action:** each surface turns a messy operational domain into a compact decision lane that leaders, operators, and technical teams can inspect together.
- **Representative data, no live secrets:** the repos use synthetic records and public-safe evidence shapes only. No patient, sample, lab, customer, credential, or proprietary assay data belongs in the public proof surface.
- **Buyer-readable GTM:** the same page has to make sense to a founder, CFO, quality lead, product owner, engineer, and investor reviewer without requiring a private walkthrough.
- **Evidence before claims:** every route points back to concrete artifacts, gates, and review posture so the story is inspectable rather than just positioned.

## Operating workflow

1. Model the release lane: capture assay family, batch evidence, calibration state, stability attachments, variance pressure, and QA owner.
2. Score the readiness gate: separate fresh, watch, and blocking gaps before the lot reaches downstream clinical, manufacturing, or commercial handoff.
3. Route the packet: turn each gap into one owner, one proof artifact, and one release-safe next action.

## What it includes

- ASP.NET Core minimal API in C#
- synthetic assay snapshots, readiness gaps, and release packets
- operator surfaces for:
  - `/assay-lane`
  - `/readiness-gates`
  - `/variance-watch`
  - `/verification`
  - `/docs`
- structured JSON endpoints under `/api/*`
- static Pages export with `robots.txt`, `sitemap.xml`, and `CNAME`

## Screenshots

![Overview](./screenshots/01-overview.svg)
![Assay lane](./screenshots/02-assay-lane.svg)
![Variance watch](./screenshots/03-variance-watch.svg)

## Verification

- synthetic assay and release evidence only
- no patient, clinician, or proprietary biotech secrets
- no claim of CLIA, GxP, FDA, or clinical compliance
- this is a control-plane proof surface for workflow depth, not a compliance certification claim

## Local run

```powershell
dotnet test
dotnet run --project src/AssayReleaseReadinessBoard.Api -- --demo
dotnet run --project src/AssayReleaseReadinessBoard.Api
```

Then open:

- `http://127.0.0.1:5088/`
- `http://127.0.0.1:5088/assay-lane`
- `http://127.0.0.1:5088/readiness-gates`
- `http://127.0.0.1:5088/variance-watch`

## Render static site

```powershell
dotnet run --project src/AssayReleaseReadinessBoard.Api -- --prerender
```

## Related docs

- [Embedded framing](./docs/KINETIC_GAIN_EMBEDDED.md)
- [Origin story](./docs/ORIGIN.md)
