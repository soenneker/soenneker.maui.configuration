using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using System.IO;
using Microsoft.Maui.Storage;
using Soenneker.Extensions.Task;

namespace Soenneker.Maui.Configuration;

/// <summary>
/// A utility library for MAUI configuration related operations
/// </summary>
public static class MauiConfigurationUtil
{
    /// <summary>
    /// Loads the application configuration from JSON files (appsettings.json, appsettings.debug.json, appsettings.release.json).
    /// </summary>
    /// <param name="isDebug">Specifies whether to load debug or release configuration. Defaults to auto-detection.</param>
    /// <returns>An <see cref="IConfiguration"/> instance.</returns>
    public static IConfiguration Load(bool isDebug)
    {
        var configBuilder = new ConfigurationBuilder();

        using Stream? settings = OpenSettings("appsettings.json");
        using Stream? environment = OpenSettings(isDebug ? "appsettings.debug.json" : "appsettings.release.json");

        if (settings != null)
            configBuilder.AddJsonStream(settings);
        if (environment != null)
            configBuilder.AddJsonStream(environment);

        return configBuilder.Build();
    }

    private static Stream? OpenSettings(string fileName)
    {
        try
        {
            return FileSystem.OpenAppPackageFileAsync(fileName).AwaitSyncSafe();
        }
        catch (FileNotFoundException)
        {
            Debug.WriteLine($"{fileName} not found. Skipping...");
            return null;
        }
    }
}
