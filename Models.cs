using System.Windows.Media;

namespace DashboardFlowWin;

public enum DashboardRoute
{
    FlowMap,
    Dashboard,
    Workflow,
    Servers,
    Docker,
    Cloudflare,
    Costs,
    Alerts,
    Profile
}

/// <summary>Eintrag in der Seitenleiste: Route, Titel und Web-Pfad.</summary>
public sealed record RouteInfo(DashboardRoute Route, string Title, string Path);

/// <summary>Karte in der Flow-Map.</summary>
public sealed record FlowStep(string Title, string Subtitle, Color Tint)
{
    public string Initial => string.IsNullOrEmpty(Title) ? "?" : Title[..1];
    public SolidColorBrush TintBrush => new(Tint);
}

public sealed record EnvironmentOption(string Name, string Url);

public static class Catalog
{
    public static readonly IReadOnlyList<RouteInfo> Routes = new[]
    {
        new RouteInfo(DashboardRoute.FlowMap,    "Flow Map",   "/dashboard"),
        new RouteInfo(DashboardRoute.Dashboard,  "Dashboard",  "/dashboard"),
        new RouteInfo(DashboardRoute.Workflow,   "Workflow",   "/workflow"),
        new RouteInfo(DashboardRoute.Servers,    "Server",     "/servers"),
        new RouteInfo(DashboardRoute.Docker,     "Docker",     "/docker"),
        new RouteInfo(DashboardRoute.Cloudflare, "Cloudflare", "/cloudflare"),
        new RouteInfo(DashboardRoute.Costs,      "Costs",      "/costs"),
        new RouteInfo(DashboardRoute.Alerts,     "Alerts",     "/alerts"),
        new RouteInfo(DashboardRoute.Profile,    "Profile",    "/profile"),
    };

    public static readonly IReadOnlyList<FlowStep> FlowSteps = new[]
    {
        new FlowStep("Dashboard",   "Live overview of servers, containers, alerts and DNS.",     Color.FromRgb(0x34, 0xC7, 0x59)),
        new FlowStep("Server",      "SSH monitoring for status, CPU, RAM, disk and uptime.",     Color.FromRgb(0x0A, 0x84, 0xFF)),
        new FlowStep("Docker",      "Container status, resources and restart detection.",        Color.FromRgb(0x32, 0xAD, 0xE6)),
        new FlowStep("Services",    "Health checks and reachability of your services.",          Color.FromRgb(0x30, 0xD1, 0x58)),
        new FlowStep("Cloudflare",  "Zones, DNS records and sync with your Cloudflare account.", Color.FromRgb(0xFF, 0x9F, 0x0A)),
        new FlowStep("Deployments", "SSH-based deployments with status and retry.",              Color.FromRgb(0x5E, 0x5C, 0xE6)),
        new FlowStep("Costs",       "Keep workspace costs in view.",                             Color.FromRgb(0xFF, 0xD6, 0x0A)),
        new FlowStep("Alerts",      "Read and resolve warnings and trigger notifications.",      Color.FromRgb(0xFF, 0x45, 0x3A)),
        new FlowStep("Workflow",    "Connect and document project building blocks visually.",    Color.FromRgb(0xBF, 0x5A, 0xF2)),
    };

    public static readonly IReadOnlyList<EnvironmentOption> Environments = new[]
    {
        new EnvironmentOption("Production", AppConfig.ProductionBaseUrl),
        new EnvironmentOption("Local :8000", "http://127.0.0.1:8000"),
        new EnvironmentOption("Local :8080", "http://127.0.0.1:8080"),
    };
}
