# assay-release-readiness-board

Biotech / diagnostics operator surface in C# for keeping assay release packets, calibration freshness, stability evidence, variance review, and QA signoff in one readable control plane.

## Why this matters

Biotech teams do not need another vague compliance landing page. They need a board that keeps batch evidence, calibration freshness, stability attachments, analytical variance, and final release attestation visible together before weak packets reach downstream handoff.

This repo is the public proof surface for that pattern:

- `Hosted preview planned` for a browser-based assay release-readiness board
- `Embedded by engagement` for teams that need the routing model inside a regulated assay or lot-release workflow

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
