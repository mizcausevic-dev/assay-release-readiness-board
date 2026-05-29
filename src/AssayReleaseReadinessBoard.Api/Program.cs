using System.Text.Json;
using AssayReleaseReadinessBoard.Api;

var app = AssayReleaseApplication.BuildApp(args);

if (args.Contains("--prerender"))
{
    await SiteBuilder.WriteAsync();
    return;
}

if (args.Contains("--demo"))
{
    Console.WriteLine(JsonSerializer.Serialize(AnalysisService.Summary(), new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(SampleData.AssayLane, new JsonSerializerOptions { WriteIndented = true }));
    return;
}

app.Run();

public partial class Program;

public static class AssayReleaseApplication
{
    public static WebApplication BuildApp(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        app.MapGet("/", () => Results.Content(RenderService.Overview(), "text/html"));
        app.MapGet("/assay-lane", () => Results.Content(RenderService.AssayLane(), "text/html"));
        app.MapGet("/readiness-gates", () => Results.Content(RenderService.ReadinessGates(), "text/html"));
        app.MapGet("/variance-watch", () => Results.Content(RenderService.VarianceWatch(), "text/html"));
        app.MapGet("/verification", () => Results.Content(RenderService.Verification(), "text/html"));
        app.MapGet("/docs", () => Results.Content(RenderService.Docs(), "text/html"));

        app.MapGet("/api/dashboard/summary", () => Results.Json(AnalysisService.Summary()));
        app.MapGet("/api/assay-lane", () => Results.Json(SampleData.AssayLane));
        app.MapGet("/api/readiness-gates", () => Results.Json(SampleData.Payload.Gaps));
        app.MapGet("/api/variance-watch", () => Results.Json(SampleData.ReleasePackets));
        app.MapGet("/api/verification", () => Results.Json(new[]
        {
            "Synthetic assay and lot-release evidence only; no patient, lab, or proprietary biotech data is published.",
            "Readiness gates, calibration freshness, stability evidence, and QA signoff are modeled as operator surfaces.",
            "This repo demonstrates biotech workflow depth without claiming CLIA, GxP, FDA, or clinical compliance."
        }));
        app.MapGet("/api/sample", () => Results.Text(RenderService.Sample(), "application/json"));

        return app;
    }
}

public static class SiteBuilder
{
    public static async Task WriteAsync()
    {
        var root = FindRepoRoot();
        var siteDir = Path.Combine(root, "site");
        Directory.CreateDirectory(siteDir);

        var pages = new Dictionary<string, string>
        {
            ["index.html"] = RenderService.Overview(),
            [Path.Combine("assay-lane", "index.html")] = RenderService.AssayLane(),
            [Path.Combine("readiness-gates", "index.html")] = RenderService.ReadinessGates(),
            [Path.Combine("variance-watch", "index.html")] = RenderService.VarianceWatch(),
            [Path.Combine("verification", "index.html")] = RenderService.Verification(),
            [Path.Combine("docs", "index.html")] = RenderService.Docs()
        };

        foreach (var (relative, html) in pages)
        {
            var target = Path.Combine(siteDir, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            await File.WriteAllTextAsync(target, html);
        }

        var apiDir = Path.Combine(siteDir, "api");
        Directory.CreateDirectory(Path.Combine(apiDir, "dashboard"));
        await File.WriteAllTextAsync(Path.Combine(apiDir, "dashboard", "summary.json"), JsonSerializer.Serialize(AnalysisService.Summary(), new JsonSerializerOptions { WriteIndented = true }));
        await File.WriteAllTextAsync(Path.Combine(apiDir, "assay-lane.json"), JsonSerializer.Serialize(SampleData.AssayLane, new JsonSerializerOptions { WriteIndented = true }));
        await File.WriteAllTextAsync(Path.Combine(apiDir, "readiness-gates.json"), JsonSerializer.Serialize(SampleData.Payload.Gaps, new JsonSerializerOptions { WriteIndented = true }));
        await File.WriteAllTextAsync(Path.Combine(apiDir, "variance-watch.json"), JsonSerializer.Serialize(SampleData.ReleasePackets, new JsonSerializerOptions { WriteIndented = true }));
        await File.WriteAllTextAsync(Path.Combine(apiDir, "verification.json"), JsonSerializer.Serialize(new[]
        {
            "Synthetic assay and lot-release evidence only; no patient, lab, or proprietary biotech data is published.",
            "Readiness gates, calibration freshness, stability evidence, and QA signoff are modeled as operator surfaces.",
            "This repo demonstrates biotech workflow depth without claiming CLIA, GxP, FDA, or clinical compliance."
        }, new JsonSerializerOptions { WriteIndented = true }));
        await File.WriteAllTextAsync(Path.Combine(apiDir, "sample.json"), RenderService.Sample());

        const string domain = "assay.kineticgain.com";
        await File.WriteAllTextAsync(
            Path.Combine(siteDir, "robots.txt"),
            $"User-agent: *{Environment.NewLine}Allow: /{Environment.NewLine}Sitemap: https://{domain}/sitemap.xml{Environment.NewLine}");
        await File.WriteAllTextAsync(Path.Combine(siteDir, "sitemap.xml"), """
<?xml version="1.0" encoding="UTF-8"?>
<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
  <url><loc>https://assay.kineticgain.com/</loc></url>
  <url><loc>https://assay.kineticgain.com/assay-lane/</loc></url>
  <url><loc>https://assay.kineticgain.com/readiness-gates/</loc></url>
  <url><loc>https://assay.kineticgain.com/variance-watch/</loc></url>
  <url><loc>https://assay.kineticgain.com/verification/</loc></url>
  <url><loc>https://assay.kineticgain.com/docs/</loc></url>
</urlset>
""");
        await File.WriteAllTextAsync(Path.Combine(siteDir, "CNAME"), domain + Environment.NewLine);
    }

    private static string FindRepoRoot()
    {
        var current = AppContext.BaseDirectory;
        for (var i = 0; i < 8; i++)
        {
            if (File.Exists(Path.Combine(current, "assay-release-readiness-board.sln")))
            {
                return current;
            }

            current = Directory.GetParent(current)?.FullName
                ?? throw new DirectoryNotFoundException("Unable to resolve repo root.");
        }

        throw new DirectoryNotFoundException("Unable to resolve repo root.");
    }
}
