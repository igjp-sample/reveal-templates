using System.Diagnostics;

/// <summary>
/// Runs the Vite development server, which serves the client during development.
/// </summary>
internal static class ViteDevServer
{
    // The same port as in client/vite.config.ts.
    private const string Url = "http://localhost:5251";

    /// <summary>
    /// Starts the Vite development server when this server has started, and stops it when this server stops.
    /// </summary>
    public static void UseViteDevServer(this WebApplication app)
    {
        app.MapGet("/", () => Results.Redirect(Url));

        app.Lifetime.ApplicationStarted.Register(() =>
        {
            var startInfo = new ProcessStartInfo("node", ["node_modules/vite/bin/vite.js"])
            {
                WorkingDirectory = Path.Combine(app.Environment.ContentRootPath, "..", "client"),
                // Keep Vite from reading the keys that you press for "dotnet watch".
                RedirectStandardInput = true,
            };

            // Do not leave Vite running when this server crashes. This is not supported on macOS.
            if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())
            {
                startInfo.KillOnParentExit = true;
            }

            // "dotnet watch" restarts this server many times. Open the browser only at the first time.
            if (Environment.GetEnvironmentVariable("DOTNET_WATCH_ITERATION") is null or "1")
            {
                startInfo.ArgumentList.Add("--open");
            }

            var process = Process.Start(startInfo)!;

            app.Lifetime.ApplicationStopping.Register(() =>
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit();
            });
        });
    }
}
